using System;
using System.Collections.Generic;
using System.Globalization;
using System.Text;

class Loan : IComparable<Loan>
{
    public string Title { get; set; }
    public string Member { get; set; }
    public string BookCode { get; set; }
    public DateTime LoanDate { get; set; }
    public DateTime DueDate => LoanDate.AddDays(14);

    public Loan(string title, string member, string bookCode, DateTime loanDate)
    {
        Title = title;
        Member = member;
        BookCode = bookCode;
        LoanDate = loanDate;
    }

    
    public int CompareTo(Loan? other)
    {
        if (other == null) return 1;
        return DueDate.CompareTo(other.DueDate);
    }
}

class Program
{
    static void Main()
    {
        
        Console.Write("Üye Adı: ");
        string member = (Console.ReadLine() ?? "").Trim();

        Console.Write("Kitap Adı: ");
        string title = (Console.ReadLine() ?? "").Trim();

        
        string bookCode;
        while (true)
        {
            Console.Write("Kitap Kodu (Örn: LIB-2026-0042): ");
            bookCode = (Console.ReadLine() ?? "").Trim();

            string[] parts = bookCode.Split('-');
            if (bookCode.StartsWith("LIB-") && parts.Length == 3)
            {
                break;
            }
            Console.WriteLine("Geçersiz kod! 'LIB-' ile başlamalı ve '-' ile ayrılmış 3 parçadan oluşmalıdır.");
        }

        // Ödünç alma tarihi (bugünün tarihi)
        DateTime loanDate = DateTime.Today;
        Loan loan = new Loan(title, member, bookCode, loanDate);

        
        DateTime returnDate;
        while (true)
        {
            Console.Write("İade Tarihi (gg.AA.yyyy): ");
            string inputDate = (Console.ReadLine() ?? "").Trim();

            if (DateTime.TryParseExact(inputDate, "dd.MM.yyyy", CultureInfo.InvariantCulture, DateTimeStyles.None, out returnDate))
            {
                break;
            }
            Console.WriteLine("Geçersiz format! Lütfen gg.AA.yyyy şeklinde girin (Örn: 28.12.2026).");
        }

        
        int lateDays = (returnDate - loan.DueDate).Days;
        int lateFee = lateDays > 0 ? lateDays * 5 : 0;

        
        StringBuilder receipt = new StringBuilder();
        receipt.AppendLine("\n========== KÜTÜPHANE FİŞİ ==========");
        receipt.AppendLine($"Üye Adı       : {loan.Member}");
        receipt.AppendLine($"Kitap Adı     : {loan.Title}");
        receipt.AppendLine($"Kitap Kodu    : {loan.BookCode}");
        receipt.AppendLine($"Ödünç Tarihi  : {loan.LoanDate:dd.MM.yyyy}");
        receipt.AppendLine($"Son Teslim    : {loan.DueDate:dd.MM.yyyy}");
        receipt.AppendLine($"İade Tarihi   : {returnDate:dd.MM.yyyy}");
        receipt.AppendLine($"Gecikme Günü  : {(lateDays > 0 ? lateDays : 0)} gün");
        receipt.AppendLine($"Gecikme Cezası: {lateFee} TL");
        receipt.AppendLine("====================================");

        Console.WriteLine(receipt.ToString());

        
        List<Loan> loans = new List<Loan>
        {
            loan,
            new Loan("Clean Code", "Ahmet Yılmaz", "LIB-2026-0010", DateTime.Today.AddDays(-10)),
            new Loan("Design Patterns", "Ayşe Demir", "LIB-2026-0025", DateTime.Today.AddDays(-3))
        };

        loans.Sort();

        Console.WriteLine("--- Son Teslim Tarihine Göre Sıralı Liste (Bonus) ---");
        foreach (var item in loans)
        {
            Console.WriteLine($"{item.DueDate:dd.MM.yyyy} | {item.Title} - {item.Member}");
        }
    }
}
