using System;
using System.Collections.Generic;
using System.Text;

namespace DIVO_PRAPANDITA_ALFARIZY_2009_F_UTSPBO_E
{
    public class RiwayatSewa
    {
        public SewaKendaraan jenisPaket;
        public int LamaHari { get; set; }
        public string TanggalSewa { get; set; }
        public RiwayatSewa(SewaKendaraan jenisPaket, int lamaHari, string tanggalSewa)
        {
            this.jenisPaket = jenisPaket;
            LamaHari = lamaHari;
            TanggalSewa = tanggalSewa;
        }

        public void tambahSewa(string tanggalSewa) 
        {
            
        }

        public void cetakRiwayat()
        {

        }

    }
}
