using HunterPie.UI.Architecture.Validation;
using Microsoft.VisualStudio.TestTools.UnitTesting;
using System;
using System.Globalization;

namespace HunterPie.Core.Tests.Validation;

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

        var result = rule.Validate(input, CultureInfo.GetCultureInfo(culture));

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

        var result = rule.Validate(input.ToString(cultureInfo), cultureInfo);

        Assert.IsTrue(result.IsValid);
    }

    [TestMethod]
    public void Validate_Double_ShouldRejectNonNumericInput()
    {
        var rule = new ByTypeValidationRule { ValidationType = typeof(double) };

        var result = rule.Validate("abc", CultureInfo.GetCultureInfo("pt-BR"));

        Assert.IsFalse(result.IsValid);
    }

    [TestMethod]
    public void Validate_Double_ShouldRejectTheForeignDecimalSeparatorMixedWithGrouping()
    {
        var rule = new ByTypeValidationRule { ValidationType = typeof(double) };

        var result = rule.Validate("5,0,2", CultureInfo.GetCultureInfo("pt-BR"));

        Assert.IsFalse(result.IsValid);
    }

    [TestMethod]
    public void Validate_Int32_ShouldUseTheProvidedCulture()
    {
        var rule = new ByTypeValidationRule { ValidationType = typeof(int) };

        var result = rule.Validate("123456", CultureInfo.GetCultureInfo("de-DE"));

        Assert.IsTrue(result.IsValid);
    }

    [TestMethod]
    public void Validate_UnsupportedType_ShouldThrow()
    {
        var rule = new ByTypeValidationRule { ValidationType = typeof(decimal) };

        Assert.ThrowsException<InvalidCastException>(() => rule.Validate("1", CultureInfo.InvariantCulture));
    }
}
