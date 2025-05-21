using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Kvno.ProtokollApp.Shared.Helpers;
using MudBlazor.Extensions;

namespace Kvno.ProtokollApp.Server.Test;
public  class DateHelperTest
{

    [Fact]
    public void SwapUSAToGermanCulture_Should()
    {
        //Arrange
        DateHelper dateHelper = new DateHelper();
        string usaDate1 = "03.06.2024";
        string usaDate2 = "02.27.2022";

        //Act
        string result1 = dateHelper.SwapUSAGermanCultures(usaDate1);
        string result2 = dateHelper.SwapUSAGermanCultures(usaDate2);
        //Assert
        Assert.Equal("06.03.2024", result1);
        Assert.Equal("27.02.2022", result2);
    }
    [Fact]
    public void SwapGermanToUSACulture_Should()
    {
        //Arrange
        DateHelper dateHelper = new DateHelper();
        string germanDate1 = "25.09.2000";
        string germanDate2 = "15.11.2010";


        //Act
        string result1 = dateHelper.SwapUSAGermanCultures(germanDate1);
        string result2 = dateHelper.SwapUSAGermanCultures(germanDate2);
        //Assert
        Assert.Equal("09.25.2000", result1);
        Assert.Equal("11.15.2010", result2);
    }
}
