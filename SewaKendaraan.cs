using System;
using System.Collections.Generic;
using System.Text;

namespace DIVO_PRAPANDITA_ALFARIZY_2009_F_UTSPBO_E
{
    public abstract class SewaKendaraan
    {
        private string idMobil;
        private string namaPenyewa;
        private string tipeMobil;

        public string IdMobil 
        {
            get { return idMobil; } 
            set
            {
                idMobil = value;
            }
        }

        public string NamaPenyewa
        {
            get { return namaPenyewa; }
            set
            {
                
                    
                namaPenyewa = value;
            }
        }

        public string TipeMobil
        {
            get { return tipeMobil; }
            set { tipeMobil = value; }
        }

        public SewaKendaraan(string idMobil, string namaPenyewa, string tipeMobil)
        {
            IdMobil = idMobil;
            NamaPenyewa = namaPenyewa;
            TipeMobil = tipeMobil;
        }

        public abstract void tampilkanInfo();

        public abstract decimal hitungTotalSewa();

    }

    public class SewaReguler : SewaKendaraan
    {
        
        public int HargaPerhari { get; set;}
        public int LamaHari { get; set;}

        public SewaReguler(string idMobil, string namaPenyewa, string tipeMobil, int hargaPerhari, int lamaHari) : 
            base(idMobil, namaPenyewa, tipeMobil)
        {
            HargaPerhari = hargaPerhari;
            LamaHari = lamaHari;
        }

        public override decimal hitungTotalSewa()
        {
            decimal total = LamaHari * HargaPerhari;
            return total;
        }

        public override void tampilkanInfo()
        {
            Console.WriteLine($"Penyewa: {NamaPenyewa} | ID: {IdMobil} | Mobil: {TipeMobil}");
            Console.WriteLine($"Total sewa: {hitungTotalSewa()}");
        }

    }

    public class SewaPremium : SewaKendaraan
    {
        public int HargaPerhari { get; set; }
        public decimal BiayaSopir { get; set; }
        public int LamaHari { get; set; }

        public SewaPremium(string idMobil, string namaPenyewa, string tipeMobil, int hargaPerhari, int lamaHari, decimal biayaSopir):
            base(idMobil, namaPenyewa, tipeMobil)
        {
            HargaPerhari = hargaPerhari;
            BiayaSopir = biayaSopir;
            LamaHari = lamaHari;
        }

        public override decimal hitungTotalSewa()
        {
            decimal total = LamaHari * HargaPerhari + BiayaSopir;
            return total;

        }

        public override void tampilkanInfo()
        {
            Console.WriteLine($"Penyewa: {NamaPenyewa} | ID: {IdMobil} | Mobil: {TipeMobil}");
            Console.WriteLine($"Total sewa: {hitungTotalSewa()}");
        }

    }

}


