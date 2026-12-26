using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Text;

namespace Модуль_11._Взаємодія_з_файловою_системою_HW;

[Description("ресторан")]
public class Restaurant
{
    [Description("назва ресторану")]
    public string Name { get; set; } = "";

    [Description("адреса ресторану (лише A-Z, a-z, 0-9)")]
    public string Address { get; set; } = "";

    [Description("кухня ресторану (лише англійські літери)")]
    public string Cuisine { get; set; } = "";

    [Description("оцінка роботи ресторану (від 1 до 12)")]
    public int Rating { get; set; }

    [Description("кількість місць")]
    public int Seats { get; set; }

    [Description("середній чек, грн")]
    public decimal AverageBill { get; set; }
}