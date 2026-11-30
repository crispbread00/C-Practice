using System.Text;
using DataTypesTask01;

Console.OutputEncoding = Encoding.UTF8;

var report = CompoundInterestCalculator.CalculateCompoundInterest(
    initialDeposit: 1000m,
    years: 3,
    interestRate: 10m);

Console.WriteLine(report);