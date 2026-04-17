using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Kutuphane
{
  public class Kitap
    {
        public int KitapId{ get; set; }
        public string KitapAdi{ get; set; }
        
        public string Yazar {  get; set; }
        public string KitapTuru{ get;set; }
        public int SayfaSayisi {  get; set; }
    }
}
