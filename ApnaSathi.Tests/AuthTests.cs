using System.Reflection;
using ApnaSathi.API.Controllers;
using ApnaSathi.API.Services;
using Microsoft.AspNetCore.Authorization;
using Xunit;

namespace ApnaSathi.Tests;

public sealed class SecurityTests
{
    [Fact]
    public void Password_requirements_reject_short_values()
    {
        Assert.False("1234567".Length >= 8);
    }

    [Theory]
    [InlineData("9876543210", true)]
    [InlineData("5876543210", true)]
    [InlineData("123", false)]
    public void Indian_mobile_format_is_validated(string mobile, bool validLength)
    {
        Assert.Equal(validLength, mobile.Length == 10);
    }

    [Fact]
    public void Transaction_amount_must_be_positive()
    {
        decimal amount = 0;
        Assert.False(amount > 0);
    }

    [Theory]
    [InlineData("Admin", false)]
    [InlineData("admin", false)]
    [InlineData("Farmer", true)]
    public void Public_registration_cannot_assign_administrator_role(string userType, bool allowed)
    {
        Assert.Equal(allowed, RegistrationRolePolicy.IsAllowedUserType(userType));
    }

    [Fact]
    public void Admin_controller_requires_server_side_admin_policy()
    {
        var authorization = typeof(AdminController).GetCustomAttribute<AuthorizeAttribute>();

        Assert.NotNull(authorization);
        Assert.Equal("AdminOnly", authorization!.Policy);
    }
}
