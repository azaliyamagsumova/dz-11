namespace RationalNumbers;
[DeveloperInfo("Азалия", "03.12.2026")]
[DeveloperInfo("Кто-то другой")]
public class RationalNumber
{
    private int _numerator;
    private int _denominator;

    public RationalNumber(int numerator, int denominator)
    {
        if (denominator == 0)
            throw new ArgumentException("Знаменатель не может быть равен нулю");
        
        if (denominator < 0) 
        {
            numerator = -numerator;
            denominator = -denominator;
        }
        
        _numerator = numerator;
        _denominator = denominator;
        
        Reduce();
    }

    public override bool Equals(object? obj)
    {
        if (obj is not RationalNumber number)
            return false;
        return _numerator * number._denominator == _denominator * number._numerator;
    }

    public override int GetHashCode()
    {
        return HashCode.Combine(_numerator, _denominator);
    }

    public static bool operator ==(RationalNumber? number1, RationalNumber? number2)
    {
        if (ReferenceEquals(number1, number2))
            return true;
        if (number1 is null || number2 is null)
            return false;
        return number1.Equals(number2);
    }

    public static bool operator !=(RationalNumber? number1, RationalNumber? number2)
    {
        return !(number1 == number2);
    }
    
    public static bool operator <(RationalNumber number1, RationalNumber number2)
    {
        return number1._numerator * number2._denominator < number2._numerator * number1._denominator;
    }

    public static bool operator >(RationalNumber number1, RationalNumber number2)
    {
        return number1._numerator * number2._denominator > number2._numerator * number1._denominator;
    }

    public static bool operator <=(RationalNumber number1, RationalNumber number2)
    {
        return number1 < number2 || number1 == number2;
    }

    public static bool operator >=(RationalNumber number1, RationalNumber number2)
    {
        return number1 > number2 || number1 == number2;
    }
    
    public static RationalNumber operator +(RationalNumber number1, RationalNumber number2)
    {
        int numerator = number1._numerator * number2._denominator + number2._numerator * number1._denominator;
        int denominator = number1._denominator * number2._denominator;
        return new RationalNumber(numerator, denominator);
    }

    public static RationalNumber operator -(RationalNumber number1, RationalNumber number2)
    {
        int numerator = number1._numerator * number2._denominator - number2._numerator * number1._denominator;
        int denominator = number1._denominator * number2._denominator;
        return new RationalNumber(numerator, denominator);
    }
    
    public static RationalNumber operator ++(RationalNumber number)
    {
        return new RationalNumber(number._numerator + number._denominator, number._denominator);
    }

    public static RationalNumber operator --(RationalNumber number)
    {
        return new RationalNumber(number._numerator - number._denominator, number._denominator);
    }
    
    public static RationalNumber operator *(RationalNumber number1, RationalNumber number2)
    {
        return new RationalNumber(number1._numerator * number2._numerator, number1._denominator * number2._denominator);
    }
    
    public static RationalNumber operator /(RationalNumber number1, RationalNumber number2)
    {
        if (number2._numerator == 0)
            throw new DivideByZeroException("Деление на ноль невозможно");
        
        return new RationalNumber(number1._numerator * number2._denominator, number1._denominator * number2._numerator);
    }
    
    public static RationalNumber operator %(RationalNumber number1, RationalNumber number2)
    {
        if (number2._numerator == 0)
            throw new DivideByZeroException("Деление на ноль невозможно");

        int numerator = number1._numerator * number2._denominator;
        int denominator = number1._denominator * number2._numerator;
        int quotient = numerator / denominator;

        return number1 - new RationalNumber(quotient * number2._numerator, number2._denominator);
    }
    
    public static implicit operator RationalNumber(int number)
    {
        return new RationalNumber(number, 1);
    }

    public static explicit operator RationalNumber(float number)
    {
        int numerator = (int)Math.Round(number * 1000);
        return new RationalNumber(numerator, 1000);
    }

    public static implicit operator float(RationalNumber number)
    {
        return (float)number._numerator / number._denominator;
    }

    public static explicit operator int(RationalNumber number)
    {
        return number._numerator / number._denominator;
    }
    
    /// <summary>
    /// Сокращение дробей
    /// </summary>
    private void Reduce()
    {
        int numerator = Math.Abs(_numerator);
        int denominator = Math.Abs(_denominator);

        while (denominator != 0)
        {
            int remainder = numerator % denominator;
            numerator = denominator;
            denominator = remainder;
        }

        _numerator /= numerator;
        _denominator /= numerator;
    }
    
    public override string ToString()
    {
        return $"{_numerator}/{_denominator}";
    }
}