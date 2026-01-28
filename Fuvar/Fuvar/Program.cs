using Microsoft.VisualBasic;

namespace Program
{
    class InPoint
    {
        private static List<Dictionary<string, object>> taxiDataList = [];


        private struct TaxiData
        {
            public int id;
            public int indulas;
            public int idotartam;
            public float tavolsag;
            public float viteldij;
            public float borravalo;
            public string fizetesModja;
        }



        public static void Main(string[] args)
        {
            StreamReader streamReader = new("fuvar.csv");



            while (!streamReader.EndOfStream)
            {
                try
                {
                    List<String> lineData = streamReader.ReadLine().Split(";").ToList();

                    Dictionary<string, object> taxiData = new Dictionary<string, object>();
                    taxiData.Add("id", Convert.ToInt32(lineData[0]));
                    taxiData.Add("indulas", ConvertToDateTime(lineData[1]));
                    taxiData.Add("idotartam", Convert.ToInt32(lineData[2]));
                    taxiData.Add("tavolsag", float.Parse(lineData[3]));
                    taxiData.Add("viteldij", float.Parse(lineData[4]));
                    taxiData.Add("borravalo", float.Parse(lineData[5]));
                    taxiData.Add("fizetesModja", lineData[6]);

                    taxiDataList.Add(taxiData);
                }
                catch (Exception e)
                {
                    Console.WriteLine("Failed to read this line. Line was not in correct format for reading.");
                }
            }     
            streamReader.Close();

            WirteTaskNum(3);
            Console.WriteLine(Convert.ToString(taxiDataList.Count));


            WirteTaskNum(4);
            Console.WriteLine($"{GetRideDataById(6185).Count} fuvar alatt: {}$");

        }

        public static DateTime ConvertToDateTime(string data)
        {
            string[] dateTime = data.Split(' ');
            string[] dateElements = dateTime[0].Split("-");
            string[] timeElements = dateTime[1].Split(":");

            return new DateTime(
                new DateOnly(
                    Convert.ToInt32(dateElements[0]),
                    Convert.ToInt32(dateElements[1]),
                    Convert.ToInt32(dateElements[2])
                    ),
                new TimeOnly(
                    Convert.ToInt32(timeElements[0]),
                    Convert.ToInt32(timeElements[1]),
                    Convert.ToInt32(timeElements[2])
                    )
                );
        }

        public static List<Dictionary<string, object>> GetRideDataById(int driverId) {

            List<Dictionary<string, object>> driverRounds = [];

            foreach (Dictionary<string, object> item in taxiDataList)
            {
                if ((int)item["id"] == driverId)
                {
                    driverRounds.Add(item);
                }
            }

            return driverRounds;
        }

        public static float GetDriverErnings(List<Dictionary<string, object>> driverRides)
        {
            float totalEarnings()

            foreach
        }

        public static void WirteTaskNum(int num)
        {
            Console.Write($"{num}. feladat:");
        }
    }
}