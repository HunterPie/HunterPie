using HunterPie.UI.Architecture.Validation;
using Microsoft.VisualStudio.TestTools.UnitTesting;
using System;
using System.Globalization;
using System.Windows.Controls;

namespace HunterPie.UI.Tests.Architecture.Validation;

[TestClass]
public class ByTypeValidationRuleTest
{
    [DataTestMethod]
    [DataRow("pt-BR", "50,25")]
    [DataRow("de-DE", "50,25")]
    [DataRow("es-ES", "50,25")]
    [DataRow("en-US", "50.25")]
    public void Validate_Double_ShouldAcceptTheDecimalSeparatorOfTheCulture(string culture, string input)
    {
        var rule = new ByTypeValidationRule { ValidationType = typeof(double) };

        ValidationResult result = rule.Validate(input, CultureInfo.GetCultureInfo(culture));

        Assert.IsTrue(result.IsValid);
    }

    [DataTestMethod]
    [DataRow("pt-BR", 50.25)]
    [DataRow("de-DE", 50.25)]
    [DataRow("en-US", 50.25)]
    public void Validate_Double_ShouldAcceptBoundValuesFormattedWithTheCulture(string culture, double input)
    {
        var rule = new ByTypeValidationRule { ValidationType = typeof(double) };
        var cultureInfo = CultureInfo.GetCultureInfo(culture);

        ValidationResult result = rule.Validate(input.ToString(cultureInfo), cultureInfo);

        Assert.IsTrue(result.IsValid);
    }

    [TestMethod]
    public void Validate_Double_ShouldRejectNonNumericInput()
    {
        var rule = new ByTypeValidationRule { ValidationType = typeof(double) };

        ValidationResult result = rule.Validate("abc", CultureInfo.GetCultureInfo("pt-BR"));

        Assert.IsFalse(result.IsValid);
    }

    [TestMethod]
    public void Validate_Double_ShouldRejectTheForeignDecimalSeparator()
    {
        var rule = new ByTypeValidationRule { ValidationType = typeof(double) };

        ValidationResult result = rule.Validate("50.25", CultureInfo.GetCultureInfo("pt-BR"));

        Assert.IsFalse(result.IsValid);
    }

    [DataTestMethod]
    [DataRow(typeof(int))]
    [DataRow(typeof(long))]
    public void Validate_Integer_ShouldUseTheNegativeSignOfTheProvidedCulture(Type type)
    {
        var rule = new ByTypeValidationRule { ValidationType = type };
        var culture = (CultureInfo)CultureInfo.InvariantCulture.Clone();
        culture.NumberFormat.NegativeSign = "~";

        Assert.IsTrue(rule.Validate("~5", culture).IsValid);
        Assert.IsFalse(rule.Validate("~5", CultureInfo.InvariantCulture).IsValid);
    }

    [TestMethod]
    public void Validate_UnsupportedType_ShouldThrow()
    {
        var rule = new ByTypeValidationRule { ValidationType = typeof(decimal) };

        Assert.ThrowsException<InvalidCastException>(() => rule.Validate("1", CultureInfo.InvariantCulture));
    }
}