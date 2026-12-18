using DocumentFormat.OpenXml;
using DocumentFormat.OpenXml.Packaging;
using DocumentFormat.OpenXml.Spreadsheet;
using GrapeCity.Documents.Excel;
using GrapeCity.Documents.Pdf;
using Microsoft.Graph.Models;
using System;
using System.Collections.Generic;
using System.Data;
using System.Drawing;
using System.IO;
using System.IO.Packaging;
using System.Linq;
using static CMM.Reports.JimProjectStatusReport;

namespace CMM
{
    public class CMMGrapeCityLicense
    {

        public static string GetLicenseKey()
        {
            //1.6.25
            string licenseKey = GlobalSettings.GetValue(459);


            licenseKey = "Critical Mass Media,844279617172261#A1xB8dOV4MC3kZI3yVy46QjJnN9kERnR6bmlUY0xWa9U7RmxmUKt6MPNWRMt6bFJETvgTdXJjNh5kMjdVZzRzRHFVb0xUex36b6BldOhDNGJ5N6cGSoVDdPV6Tz86Nwp6UUhFTnZlR6hkYQdHONdkQMpXUNpGeON5cwlzYhBjd8MDWyBTQXxkVuVnWhNnbxA7Ky8WSshnSYFnM65kRh3kR6N4bLlHVNhnVrVGNtRXa6FVZyIUTWJTSutCNHZlb9ZlUJ9GTGJmbz36UhN7d9UzVPRVYQ36Nmh6VXVmQupEcBVGOr5kYhJXa6knd6dHc6ZXUUdUQiZUdCBlcJ9WdyE4d5hjbz2SVjZFdE9EOWNmcsZlWGtSanVmR8kEN4FjS6FzV4MjNrpUbsRkWLdlSqJncthmI0IyUiwyMwQDM8czM5ATM0IicfJye=#Qf35VfiYVVPRlI0IyQiwiI9YHI4VmTuAyZul6Zh5WSgI7bmBCduVWb5N6bEByQHJiOi8kI1xSfio4QTtkI0IyQiwiI9YHI4VmTuAiZkBFIy3mZgQnbl5Wdj3GRgM4RiojIOJyes4nISZ4NIJiOiMkIsISO6BCdl9kLgQmcvdFIy3mZgQnbl5Wdj3GRgM4RiojIOJyes4nI4k5VCJiOiMkIsISO6BCdl9kLgwWZjhXRgI7bmBCduVWb5N6bEByQHJiOi8kI1tlOiQmcQJCLiETM8ATMwACOwEDM6IDMyIiOiQncDJCLiEWakVWTgM7ch5EIsF6YpRXayNkI0ISYONkIsISM6IjM7EzNxYTO7IDN4gjI0ICZJJye0ICRiwiI34zZ6ZDMMFjc44kSp34R6oGOzkEU8ZGeK3kMOZFUrIGdCpmUfd3S";

            return licenseKey;


        }
    }


}

  