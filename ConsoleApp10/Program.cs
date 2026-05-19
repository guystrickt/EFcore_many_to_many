using EfCoreExample.Data;
using EfCoreExample.Models;
using EfCoreExample.Data;
using EfCoreExample.Models;
using Microsoft.EntityFrameworkCore;
using System.Linq;




   using var db = new AppDbContext();

   db.Database.Migrate();

   if (!db.Tags.Any())
   {
       db.Tags.AddRange(
           new Tag { Name = "VIP" },
           new Tag { Name = "Remote" },
           new Tag { Name = "Partner" },
           new Tag { Name = "Priority" }
       );
       db.SaveChanges();
   }

   var contact1 = db.Contacts.Find(1); 
   var contact2 = db.Contacts.Find(2); 
   var tagVip = db.Tags.FirstOrDefault(t => t.Name == "VIP");
   var tagRemote = db.Tags.FirstOrDefault(t => t.Name == "Remote");
   var tagPartner = db.Tags.FirstOrDefault(t => t.Name == "Partner");

   if (contact1 != null && tagVip != null && tagRemote != null)
   {
       if (!db.ContactTags.Any(ct => ct.ContactId == contact1.Id && ct.TagId == tagVip.Id))
       {
           db.ContactTags.Add(new ContactTag { ContactId = contact1.Id, TagId = tagVip.Id });
       }
       if (!db.ContactTags.Any(ct => ct.ContactId == contact1.Id && ct.TagId == tagRemote.Id))
       {
           db.ContactTags.Add(new ContactTag { ContactId = contact1.Id, TagId = tagRemote.Id });
       }
   }

   if (contact2 != null && tagPartner != null && tagVip != null)
   {
       if (!db.ContactTags.Any(ct => ct.ContactId == contact2.Id && ct.TagId == tagPartner.Id))
       {
           db.ContactTags.Add(new ContactTag { ContactId = contact2.Id, TagId = tagPartner.Id });
       }
       if (!db.ContactTags.Any(ct => ct.ContactId == contact2.Id && ct.TagId == tagVip.Id))
       {
           db.ContactTags.Add(new ContactTag { ContactId = contact2.Id, TagId = tagVip.Id });
       }
   }

   db.SaveChanges();

   Console.WriteLine("--- Шаг 5: Стартовые теги и связи добавлены ---");
   Console.WriteLine("\n--- Шаг 6: Вывод контактов с тегами и тегов с контактами ---");


   Console.WriteLine("Контакты с тегами:");
   var contactsWithTags = db.Contacts
       .Include(c => c.ContactTags)
           .ThenInclude(ct => ct.Tag)
       .ToList();

   foreach (var contact in contactsWithTags)
   {
       var tagNames = contact.ContactTags.Any()
           ? string.Join(", ", contact.ContactTags.Select(ct => ct.Tag?.Name))
           : "(тегов нет)";
       Console.WriteLine($"{contact.FullName} | {tagNames}");
   }

   Console.WriteLine("\nТеги с контактами:");

   var tagsWithContacts = db.Tags
       .Include(t => t.ContactTags)
           .ThenInclude(ct => ct.Contact)
       .ToList();

   foreach (var tag in tagsWithContacts)
   {
       var contactNames = tag.ContactTags.Any()
           ? string.Join(", ", tag.ContactTags.Select(ct => ct.Contact?.FullName))
           : "(нет контактов)";
       Console.WriteLine($"{tag.Name} | {contactNames}");
   }

   Console.WriteLine("\n--- SQL лог запросов из Шага 6 будет виден выше ---");
Console.WriteLine("\n--- Шаг 7: Фильтрация контактов с тегом 'VIP' ---");

string targetTagName = "VIP";
var vipContactsQuery = db.Contacts
    .Where(c => c.ContactTags.Any(ct => ct.Tag != null && ct.Tag.Name == targetTagName));

var vipContacts = vipContactsQuery.ToList();

Console.WriteLine($"Контакты с тегом '{targetTagName}':");
foreach (var contact in vipContacts)
{
    Console.WriteLine($"- {contact.FullName}");
}

Console.WriteLine($"\n--- SQL лог запроса для фильтрации (с EXISTS или JOIN) будет виден выше ---");

public class ContactListItemDto
{
    public int Id { get; set; }
    public string FullName { get; set; }
    public string? DepartmentName { get; set; } 
    public int TagCount { get; set; }
}

Console.WriteLine("\n--- Шаг 9: Сценарий A - Include одного уровня (Contact + Department) ---");

var contactsWithDepartment = db.Contacts
    .Include(c => c.Department) 
    .AsNoTracking() 
    .ToList();

Console.WriteLine("Контакты с отделом:");
foreach (var contact in contactsWithDepartment)
{
    Console.WriteLine($"{contact.FullName} | Отдел: {contact.Department?.Name ?? "Не назначен"}");
}
Console.WriteLine("\n--- SQL лог для Шага 9 (один SELECT с JOIN) будет виден выше ---");
Console.WriteLine("\n--- Шаг 10: Сценарий B - Загрузка полного графа (Contact + Department + Tags) ---");


var fullGraphContacts = db.Contacts
    .Include(c => c.Department)
    .Include(c => c.ContactTags)
        .ThenInclude(ct => ct.Tag)
    .AsNoTracking()
    .ToList();

Console.WriteLine("Контакты с отделом и тегами:");
foreach (var contact in fullGraphContacts)
{
    var tagNames = contact.ContactTags.Count > 0
        ? string.Join(", ", contact.ContactTags.Select(ct => ct.Tag?.Name))
        : "(тегов нет)";
    Console.WriteLine($"{contact.FullName} | Отдел: {contact.Department?.Name ?? "Не назначен"} | Теги: {tagNames}");
}

Console.WriteLine("\n--- SQL лог для Шага 10 (более сложный SELECT с JOIN'ами) будет виден выше ---");
Console.WriteLine("\n--- Шаг 11: Сценарий C - Проекция в DTO (без Include) ---");

var contactDtos = db.Contacts
    .Select(c => new ContactListItemDto
    {
        Id = c.Id,
        FullName = c.FullName,
        DepartmentName = c.Department != null ? c.Department.Name : null, 
        TagCount = c.ContactTags.Count 
    })
    .AsNoTracking()
    .ToList();

Console.WriteLine("Список контактов (DTO):");
foreach (var dto in contactDtos)
{
    Console.WriteLine($"ID: {dto.Id}, Имя: {dto.FullName}, Отдел: {dto.DepartmentName ?? "Не назначен"}, Кол-во тегов: {dto.TagCount}");
}
Console.WriteLine("\n--- SQL лог для Шага 11 (более компактный SELECT) будет виден выше ---");
Console.WriteLine("\n--- Шаг 12: Сценарий D - N+1 (намеренный антипример) ---");

var contactsForNPlus1 = db.Contacts.AsNoTracking().ToList();
Console.WriteLine($"Загружено {contactsForNPlus1.Count} контактов.");

Console.WriteLine("Имитация N+1 запросов для загрузки Department:");
foreach (var contact in contactsForNPlus1)
{

    var department = db.Entry(contact).Reference(c => c.Department).Query().FirstOrDefault();
    Console.WriteLine($" - {contact.FullName} | Отдел: {department?.Name ?? "Не назначен"}");
}

Console.WriteLine("\n--- SQL лог для Шага 12 (1 запрос для контактов + N запросов для Department) будет виден выше ---");

Console.WriteLine("\n... Исправленный вариант (эквивалент Шага 9):");
var contactsFixed = db.Contacts
    .Include(c => c.Department)
    .AsNoTracking()
    .ToList();
Console.WriteLine("Контакты с отделом (исправлено):");
foreach (var contact in contactsFixed)
{
    Console.WriteLine($" - {contact.FullName} | Отдел: {contact.Department?.Name ?? "Не назначен"}");
}
Console.WriteLine("\n--- SQL лог исправленного запроса (один SELECT с JOIN) будет виден выше ---");
Console.WriteLine("\n--- Шаг 13: Сценарий E - AsSplitQuery ---");


var fullGraphContactsSplit = db.Contacts
    .Include(c => c.Department)
    .Include(c => c.ContactTags)
        .ThenInclude(ct => ct.Tag)
    .AsSplitQuery() 
    .AsNoTracking()
    .ToList();

Console.WriteLine("Контакты с отделом и тегами (AsSplitQuery):");
foreach (var contact in fullGraphContactsSplit)
{
    var tagNames = contact.ContactTags.Count > 0
        ? string.Join(", ", contact.ContactTags.Select(ct => ct.Tag?.Name))
        : "(тегов нет)";
    Console.WriteLine($"{contact.FullName} | Отдел: {contact.Department?.Name ?? "Не назначен"} | Теги: {tagNames}");
}

Console.WriteLine("\n--- SQL лог для Шага 13 (несколько SELECT'ов) будет виден выше ---");
Console.WriteLine("\n--- Шаг ★: Самостоятельный элемент - GetContactCardAsync ---");

async Task<ContactListItemDto?> GetContactCardAsyncEagerLoading(int contactId)
{
var contact = await db.Contacts
    .Include(c => c.Department)
    .Include(c => c.ContactTags)
        .ThenInclude(ct => ct.Tag)
    .AsNoTracking()
    .FirstOrDefaultAsync(c => c.Id == contactId);

if (contact == null)
{
return null;
}

return new ContactListItemDto
{
Id = contact.Id,
FullName = contact.FullName,
DepartmentName = contact.Department?.Name,
TagCount = contact.ContactTags.Count,

};
}

public class ContactCardDto
{
    public int Id { get; set; }
    public string FullName { get; set; }
    public string? DepartmentName { get; set; }
    public string TagNames { get; set; } = ""; 
}

async Task<ContactCardDto?> GetContactCardAsyncEagerLoadingNewDto(int contactId)
{
    var contact = await db.Contacts
        .Include(c => c.Department)
        .Include(c => c.ContactTags)
            .ThenInclude(ct => ct.Tag)
        .AsNoTracking()
        .FirstOrDefaultAsync(c => c.Id == contactId);

    if (contact == null)
    {
        return null;
    }

    return new ContactCardDto
    {
        Id = contact.Id,
        FullName = contact.FullName,
        DepartmentName = contact.Department?.Name,
        TagNames = string.Join(", ", contact.ContactTags.Select(ct => ct.Tag?.Name))
    };
}

async Task<ContactCardDto?> GetContactCardAsyncProjection(int contactId)
{
    var contactCard = await db.Contacts
        .Where(c => c.Id == contactId)
        .Select(c => new ContactCardDto
        {
            Id = c.Id,
            FullName = c.FullName,
            DepartmentName = c.Department != null ? c.Department.Name : null,
            TagNames = EF.Functions.StringAgg(c.ContactTags.Select(ct => ct.Tag.Name), ",") 
        })
        .AsNoTracking()
        .FirstOrDefaultAsync();

    var contactCardSimple = await db.Contacts
       .Where(c => c.Id == contactId)
       .Select(c => new
       {
           Contact = c,
           TagNames = c.ContactTags.Select(ct => ct.Tag.Name).ToList()
       })
       .AsNoTracking()
       .FirstOrDefaultAsync();

    if (contactCardSimple == null) return null;

    return new ContactCardDto
    {
        Id = contactCardSimple.Contact.Id,
        FullName = contactCardSimple.Contact.FullName,
        DepartmentName = contactCardSimple.Contact.Department?.Name,
        TagNames = string.Join(", ", contactCardSimple.TagNames)
    };
}

int testContactId = 1; 

Console.WriteLine("\n--- Eager Loading (GetContactCardAsyncEagerLoadingNewDto) ---");
var eagerCard = await GetContactCardAsyncEagerLoadingNewDto(testContactId);
if (eagerCard != null)
{
    Console.WriteLine($"ID: {eagerCard.Id}, Имя: {eagerCard.FullName}, Отдел: {eagerCard.DepartmentName}, Теги: {eagerCard.TagNames}");
}
else
{
    Console.WriteLine($"Контакт с ID {testContactId} не найден.");
}
Console.WriteLine("\n--- SQL лог для Eager Loading будет виден выше ---");


Console.WriteLine("\n--- Projection (GetContactCardAsyncProjection) ---");
var projectedCard = await GetContactCardAsyncProjection(testContactId);
if (projectedCard != null)
{
    Console.WriteLine($"ID: {projectedCard.Id}, Имя: {projectedCard.FullName}, Отдел: {projectedCard.DepartmentName}, Теги: {projectedCard.TagNames}");
}
else
{
    Console.WriteLine($"Контакт с ID {testContactId} не найден.");
}
Console.WriteLine("\n--- SQL лог для Projection будет виден выше ---");

Console.WriteLine("\n--- Сравнение: какой вариант отправляет меньше данных? ---");
Console.WriteLine("Проекция (Projection) отправляет меньше данных, так как она запрашивает только необходимые поля, в то время как Eager Loading загружает полные объекты связанных сущностей.");



