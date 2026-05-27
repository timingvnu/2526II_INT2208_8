namespace CS2045;

public enum RiskLevel
{
    Low,
    Medium,
    High
}

public class CreditService
{
    public static string Review(int age, double income, int credit_score, char employment)
    {
        if(age < 18 || age > 65)
        {
            return "Invalid Input";
        }

        income = Math.Round(income, 1);

        if(income < 5.0 || income > 500.0)
        {
            return "Invalid Input";
        }

        if(credit_score < 300 || credit_score > 850)
        {
            return "Invalid Input";
        }

        if (employment != 'C' && employment != 'F')
        {
            return "Invalid Input";
        }

        RiskLevel risk_level = credit_score switch
        {
            <= 500 => RiskLevel.High,
            <= 700 => RiskLevel.Medium,
            _ => RiskLevel.Low
        };

        if (risk_level == RiskLevel.High)
        {
            return "REJECT";
        }

        bool isIncomeBelow15 = income < 15.0;
        bool isInContract = employment == 'C';

        if (isIncomeBelow15)
        {
            if (!isInContract)
            {
                return "REJECT";
            }

            if (risk_level == RiskLevel.Medium)
            {
                return "REJECT";
            }
            else
            {
                return "MANUAL REVIEW";
            }
        }
        else
        {
            if (isInContract)
            {
                return "APPROVE";

            }
            else
            {
                return "MANUAL REVIEW";
            }
        }
    }
}