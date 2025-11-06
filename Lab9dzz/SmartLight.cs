using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Newtonsoft.Json;

namespace Lab9dzz
{
    internal class SmartLight
    {
        public bool IsOn {  get; private set; }
        public int Brightness { get; set; }
        public event Action<string> OnStateChanged;
        public void Toggle()
        {
            IsOn = !IsOn;
            OnStateChanged?.Invoke(IsOn? "Свет включен":"Свет выключе");

        }
        public string ToJoson()=>JsonConvert.SerializeObject(this);
        public static SmartLight FromJson(string json) => JsonConvert.DeserializeObject<SmartLight>(json);
    }
}
