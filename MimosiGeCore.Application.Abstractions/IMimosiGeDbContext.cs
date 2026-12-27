using Microsoft.EntityFrameworkCore;
using MimosiGeCore.Domain.Models;

namespace MimosiGeCore.Application.Abstractions;

/// <summary>
///     სასწავლო ცენტრის ბაზის აბსტრაქცია. აპლიკაციის ფენა (რეპოზიტორიები) კონკრეტულ DbContext-ს არ იცნობს,
///     მხოლოდ ამ ინტერფეისს. რეალიზაცია MimosiGeDbPart-ის MimosiGeDbContext-ია
/// </summary>
public interface IMimosiGeDbContext
{
    DbSet<AcademicYear> AcademicYears { get; }
    DbSet<BankAccount> BankAccounts { get; }
    DbSet<BankTransaction> BankTransactions { get; }
    DbSet<Course> Courses { get; }
    DbSet<CrmAnswerType> CrmAnswerTypes { get; }
    DbSet<CrmCallType> CrmCallTypes { get; }
    DbSet<CrmCall> CrmCalls { get; }
    DbSet<ErrorLogText> ErrorLogTexts { get; }
    DbSet<GeoMonth> GeoMonths { get; }
    DbSet<GroupDayTimePlace> GroupDayTimePlaces { get; }
    DbSet<GroupOrderDayTimePlace> GroupOrderDayTimePlaces { get; }
    DbSet<GroupOrderNumber> GroupOrderNumbers { get; }
    DbSet<GroupOrderStudent> GroupOrderStudents { get; }
    DbSet<GroupOrderTeacher> GroupOrderTeachers { get; }
    DbSet<GroupOrder> GroupOrders { get; }
    DbSet<GroupOrdersMode> GroupOrdersMode { get; }
    DbSet<GroupSize> GroupSizes { get; }
    DbSet<Group> Groups { get; }
    DbSet<GroupByStudent> GroupsByStudents { get; }
    DbSet<GroupByTeacher> GroupsByTeachers { get; }
    DbSet<Holiday> Holidays { get; }
    DbSet<Human> Humans { get; }
    DbSet<LessonStatus> LessonStatuses { get; }
    DbSet<Lesson> Lessons { get; }
    DbSet<LessonByStudent> LessonsByStudents { get; }
    DbSet<LessonCheckCreateErrorLog> LessonsCheckCreateErrorLogs { get; }
    DbSet<OperationMonth> OperationMonths { get; }
    DbSet<Payment> Payments { get; }
    DbSet<Room> Rooms { get; }
    DbSet<RsCountry> RsCountries { get; }
    DbSet<RsQuoteType> RsQuoteTypes { get; }
    DbSet<SalaryDayOrder> SalaryDayOrders { get; }
    DbSet<SalaryDayOrderWeekDay> SalaryDayOrderWeekDays { get; }
    DbSet<SalaryHeader> SalaryHeaders { get; }
    DbSet<SalaryHeaderOrder> SalaryHeaderOrders { get; }
    DbSet<SalaryLine> SalaryLines { get; }
    DbSet<SalaryLineDetail> SalaryLinesDetails { get; }
    DbSet<SalaryOrderNumber> SalaryOrderNumbers { get; }
    DbSet<SalaryOrderWeekDay> SalaryOrderWeekDays { get; }
    DbSet<SalaryOrder> SalaryOrders { get; }
    DbSet<SalaryPartType> SalaryPartTypes { get; }
    DbSet<SalaryPart> SalaryParts { get; }
    DbSet<StudentContractDetail> StudentContractDetails { get; }
    DbSet<StudentContract> StudentContracts { get; }
    DbSet<StudentPayer> StudentPayers { get; }
    DbSet<StudentStatus> StudentStatuses { get; }
    DbSet<TeacherContract> TeacherContracts { get; }
    DbSet<TeacherSalaryScheme> TeacherSalarySchemes { get; }
    DbSet<LessonStartTime> LessonStartTimes { get; }
    DbSet<WeekDay> WeekDays { get; }
    DbSet<WorkHourGroup> WorkHourGroups { get; }
    DbSet<WorkHour> WorkHours { get; }
}
