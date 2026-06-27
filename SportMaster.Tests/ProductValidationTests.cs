using Microsoft.VisualStudio.TestTools.UnitTesting;
using SportMaster.Models;
using SportMaster.Services;

namespace SportMaster.Tests;

[TestClass]
public class ProductValidationTests
{
    [TestMethod]
    public void CalculateFinalPrice_WhenDiscountApplied_ShouldReturnReducedPrice()
    {
        var result = ProductRules.CalculateFinalPrice(1000, 10);

        Assert.AreEqual(900m, result);
    }

    [TestMethod]
    public void CheckStock_WhenQuantityGreaterThanStock_ShouldReturnFalse()
    {
        var result = ProductRules.CanReserveStock(3, 5);

        Assert.IsFalse(result);
    }

    [TestMethod]
    public void ProductArticle_WhenUnique_ShouldReturnTrue()
    {
        var result = ProductRules.IsArticleUnique(new[] { "RUN001", "FIT001" }, "GYM999");

        Assert.IsTrue(result);
    }

    [TestMethod]
    public void ProductDiscount_WhenInRange_ShouldReturnTrue()
    {
        Assert.IsTrue(ProductRules.IsDiscountValid(25));
    }

    [TestMethod]
    public void ProductDiscount_WhenOutOfRange_ShouldReturnFalse()
    {
        Assert.IsFalse(ProductRules.IsDiscountValid(120));
    }

    [TestMethod]
    public void ProductName_WhenNotEmpty_ShouldReturnTrue()
    {
        Assert.IsTrue(ProductRules.IsProductNameValid("Гантели"));
    }

    [TestMethod]
    public void ProductPrice_WhenNegative_ShouldReturnFalse()
    {
        Assert.IsFalse(ProductRules.IsPriceValid(-1));
    }

    [TestMethod]
    public void ProductPrice_WhenPositive_ShouldReturnTrue()
    {
        Assert.IsTrue(ProductRules.IsPriceValid(1590));
    }

    [TestMethod]
    public void ProductQuantity_WhenZero_ShouldReturnFalse()
    {
        Assert.IsFalse(ProductRules.IsQuantityValid(0));
    }

    [TestMethod]
    public void SearchProducts_ByName_ShouldMatchRequestedText()
    {
        var result = ProductRules.SearchProductsByName(
            new[] { "Газонокосилка бензиновая", "Футболка спортивная", "Велосипед" },
            "газон");

        CollectionAssert.AreEqual(new[] { "Газонокосилка бензиновая" }, result);
    }
}
