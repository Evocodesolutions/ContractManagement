using Planning.Areas.Admin.Models.SetupViewModel;
using System;
using System.Collections.Generic;
using System.Data;
using System.IO;
using System.Text.RegularExpressions;
using System.Web;

namespace Planning.Helpers
{
    public static class CSVImportcs
    {
        /// <summary>
        /// Process the file supplied and process the CSV to a dynamic datatable
        /// </summary>
        /// <param name="fileName">String</param>
        /// <returns>DataTable</returns>
        public static DataTable ProcessCSV(HttpPostedFileBase fileName)
        {
            //Set up our variables 
            string Feedback = string.Empty;
            string line = string.Empty;
            string[] strArray;  
            DataTable dt = new DataTable();
            DataRow row;

            // work out where we should split on comma, but not in a sentance
            Regex r = new Regex(",(?=(?:[^\"]*\"[^\"]*\")*(?![^\"]*\"))");

            //Set the filename in to our stream
            StreamReader sr = new StreamReader(fileName.InputStream);

            //Read the first line and split the string at , with our regular express in to an array
            line = sr.ReadLine();
            strArray = r.Split(line);

            //For each item in the new split array, dynamically builds our Data columns. Save us having to worry about it.
            Array.ForEach(strArray, s => dt.Columns.Add(new DataColumn()));


            //Read each line in the CVS file until it's empty
            while ((line = sr.ReadLine()) != null)
            {
                row = dt.NewRow();

                //add our current value to our data row
                //row.ItemArray = r.Split(line);
                dt.Rows.Add(row);
            }

            //Tidy Streameader up
            sr.Dispose();

            //return a the new DataTable
            return dt;


        }

        public static List<PlanningSetupViewModel> fromfilereader(HttpPostedFileBase fileName)
        {
            using (var reader = new StreamReader(fileName.InputStream))
            {
                List<PlanningSetupViewModel> returningfata = new List<PlanningSetupViewModel>();
                while (!reader.EndOfStream)
                {
                    var line = reader.ReadLine();
                    var alldata = reader.ToString();
                    
                }
                return returningfata;
            }
        }
    }
}