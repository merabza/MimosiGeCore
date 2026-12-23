using System;
using BackendCarcass.Domain;
using MimosiGeCore.Domain.Models;
using Moq;
using Xunit;

namespace MimosiGeCore.Tests.Models;

public sealed class HolidayTests
{
    private static Holiday CreateHoliday(int id = 3)
    {
        return new Holiday
        {
            Id = id,
            HolidayName = "შობა",
            HolidayDate = new DateTime(2020, 1, 7, 0, 0, 0, DateTimeKind.Unspecified),
            IsYearly = true,
            ValidTo = null
        };
    }

    private static Holiday CreateOtherHoliday(int id = 3)
    {
        return new Holiday
        {
            Id = id,
            HolidayName = "აღდგომა",
            HolidayDate = new DateTime(2027, 5, 2, 0, 0, 0, DateTimeKind.Unspecified),
            IsYearly = false,
            ValidTo = new DateTime(2027, 12, 31, 0, 0, 0, DateTimeKind.Unspecified),
            IsOfficial = true,
            IsOwn = false
        };
    }

    [Fact]
    public void Key_Always_ReturnsNull()
    {
        // Arrange
        Holiday holiday = CreateHoliday();

        // Act
        string? key = holiday.Key;

        // Assert
        Assert.Null(key);
    }

    [Fact]
    public void Name_Get_ReturnsHolidayName()
    {
        // Arrange
        Holiday holiday = CreateHoliday();

        // Act
        string name = holiday.Name;

        // Assert
        Assert.Equal("შობა", name);
    }

    [Fact]
    public void ParentId_Always_ReturnsNull()
    {
        // Arrange
        Holiday holiday = CreateHoliday();

        // Act
        int? parentId = holiday.ParentId;

        // Assert
        Assert.Null(parentId);
    }

    [Fact]
    public void UpdateTo_WithHoliday_ReturnsTrue()
    {
        // Arrange
        Holiday holiday = CreateHoliday();

        // Act
        bool result = holiday.UpdateTo(CreateOtherHoliday());

        // Assert
        Assert.True(result);
    }

    [Fact]
    public void UpdateTo_WithHoliday_CopiesEditableFields()
    {
        // Arrange
        Holiday holiday = CreateHoliday();

        // Act
        holiday.UpdateTo(CreateOtherHoliday());

        // Assert
        Assert.Equal("აღდგომა", holiday.HolidayName);
        Assert.Equal(new DateTime(2027, 5, 2, 0, 0, 0, DateTimeKind.Unspecified), holiday.HolidayDate);
        Assert.False(holiday.IsYearly);
        Assert.Equal(new DateTime(2027, 12, 31, 0, 0, 0, DateTimeKind.Unspecified), holiday.ValidTo);
        Assert.True(holiday.IsOfficial);
        Assert.False(holiday.IsOwn);
    }

    [Fact]
    public void NewHoliday_ByDefault_IsOnlyOwn()
    {
        // Act
        Holiday holiday = CreateHoliday();

        // Assert
        Assert.False(holiday.IsOfficial);
        Assert.True(holiday.IsOwn);
    }

    [Fact]
    public void UpdateTo_WithHolidayHavingOtherId_KeepsOwnId()
    {
        // Arrange
        Holiday holiday = CreateHoliday(3);

        // Act
        holiday.UpdateTo(CreateOtherHoliday(4));

        // Assert
        Assert.Equal(3, holiday.Id);
    }

    [Fact]
    public void UpdateTo_WithOtherDataType_ReturnsFalse()
    {
        // Arrange
        Holiday holiday = CreateHoliday();

        // Act
        bool result = holiday.UpdateTo(Mock.Of<IDataType>());

        // Assert
        Assert.False(result);
    }

    [Fact]
    public void UpdateTo_WithOtherDataType_LeavesFieldsUnchanged()
    {
        // Arrange
        Holiday holiday = CreateHoliday();
        IDataType otherData = Mock.Of<IDataType>(d => d.Name == "სხვა");

        // Act
        holiday.UpdateTo(otherData);

        // Assert
        Assert.Equal("შობა", holiday.HolidayName);
        Assert.Equal(new DateTime(2020, 1, 7, 0, 0, 0, DateTimeKind.Unspecified), holiday.HolidayDate);
        Assert.True(holiday.IsYearly);
        Assert.Null(holiday.ValidTo);
        Assert.False(holiday.IsOfficial);
        Assert.True(holiday.IsOwn);
    }

    [Fact]
    public void EditFields_Always_ReturnsCopyWithEditableFields()
    {
        // Arrange
        Holiday holiday = CreateOtherHoliday(3);

        // Act
        object fields = holiday.EditFields();

        // Assert
        Holiday copy = Assert.IsType<Holiday>(fields);
        Assert.NotSame(holiday, copy);
        Assert.Equal(3, copy.Id);
        Assert.Equal("აღდგომა", copy.HolidayName);
        Assert.Equal(new DateTime(2027, 5, 2, 0, 0, 0, DateTimeKind.Unspecified), copy.HolidayDate);
        Assert.False(copy.IsYearly);
        Assert.Equal(new DateTime(2027, 12, 31, 0, 0, 0, DateTimeKind.Unspecified), copy.ValidTo);
        Assert.True(copy.IsOfficial);
        Assert.False(copy.IsOwn);
    }
}
