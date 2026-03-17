using System;

namespace Domain.Entities;

public class TimeTable
{
    public int Id {get;set;}
    public DayOfWeek DayOfWeek {get;set;}
    public DateTime FromTime {get;set;}
    public DateTime ToTime {get;set;}
    public DateTime CreatedDate {get;set;}
    public DateTime UpdatedDate {get;set;}
    public int GroupId {get;set;}
}
