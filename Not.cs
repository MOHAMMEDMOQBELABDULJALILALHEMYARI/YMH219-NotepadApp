using System;

namespace YMH219_NotepadApp
{
    public class Not
    {
        public string Baslik { get; set; }
        public string Icerik { get; set; }
        public DateTime Tarih { get; set; }

        public override string ToString()
        {
            return $"{Baslik} ({Tarih:dd.MM.yyyy HH:mm})";
        }
    }
}