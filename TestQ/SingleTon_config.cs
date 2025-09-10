using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace TestQ
{

    //var value1 = SingleTon_config.Instance(27).BaseNumber;    // 27
    //var value2 = SingleTon_config.Instance(28).BaseNumber;    // 27 same
    //var value3 = SingleTon_config.Instance(0).ConfigDetails.Value;

    // first thread which will crate the object will pass its value and it will be same for all others.

    public sealed class SingleTon_config
    {
        private SingleTon_config() { }
        private static readonly object lockable = new object();
        private static SingleTon_config _instance;
        public int BaseNumber { get; private set; }
        public   ConfigDetails ConfigDetails {  get; private set; }

      //  https://www.youtube.com/watch?v=r6Y0SmbufmU
        public static SingleTon_config Instance(int baseValue) // first thread which will crate the object will pass its value and it will be same for all others.
        {
            if (_instance == null)
            {
                lock (lockable)
                {
                    if (_instance == null)
                    {
                        _instance = new SingleTon_config() { BaseNumber = baseValue, ConfigDetails = new ConfigDetails { secret_count = 1, Value ="ok" } };
                    }
                }
            }
            return _instance;
        }
    }

    public class ConfigDetails
    {
        public int secret_count { get; set; }
        public string Value { get; set; }
    }
}
