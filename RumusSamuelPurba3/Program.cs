using System;

class Program
{
    static void Main()
    {
        var random = new Random();
        while (true)
        {
            TampilkanHeader();
            double panjang = BacaInputAngka("Panjang", random);
            if (panjang < 0) break;
            double lebar = BacaInputAngka("Lebar", random);
            if (lebar < 0) break;
            double hipotenusa = BacaInputAngka("Hipotenusa", random);
            if (hipotenusa < 0) break;

            Console.WriteLine("\nPilih aksi yang ingin kamu lakukan:");
            Console.WriteLine("- Hitung RPM (dari hipotenusa)");
            Console.WriteLine("- Hitung luas lingkaran (jari-jari = hipotenusa)");
            Console.WriteLine("- Penjelasan rumus oleh AI Samuel");
            Console.Write("Masukkan pilihanmu (rpm/luas/penjelasan/keluar): ");
            string pilihan = Console.ReadLine() ?? string.Empty;
            if (pilihan.Trim().ToLower() == "keluar") break;

            switch (pilihan.Trim().ToLower())
            {
                case "rpm":
                    double rpm = HitungRPM(hipotenusa);
                    Console.WriteLine($"\n{ResponRPM(rpm, random)}");
                    break;
                case "luas":
                    double luasLingkaran = HitungLuasLingkaran(hipotenusa);
                    Console.WriteLine($"\n{ResponLuas(luasLingkaran, hipotenusa, random)}");
                    break;
                case "penjelasan":
                    PenjelasanRumus(panjang, lebar, hipotenusa, random);
                    break;
                default:
                    Console.WriteLine("Pilihan tidak dikenali. Silakan masukkan rpm, luas, penjelasan, atau 'keluar'.");
                    break;
            }

            Console.WriteLine();
            Console.WriteLine("Tekan Enter untuk lanjut belajar, atau ketik 'keluar' jika sudah selesai.");
            string? lanjut = Console.ReadLine();
            if ((lanjut ?? string.Empty).Trim().ToLower() == "keluar")
                break;
            Console.Clear();
        }
    }

    static void TampilkanHeader()
    {
        Console.WriteLine("===============================================");
        Console.WriteLine("Selamat datang di Kalkulator Samuel!");
        Console.WriteLine("Belajar interaktif, mudah, dan menyenangkan!");
        Console.WriteLine("===============================================");
        Console.WriteLine("Masukkan tiga nilai berikut (angka positif):");
    }

    static double BacaInputAngka(string nama, Random random)
    {
        while (true)
        {
            Console.Write($"{nama}: ");
            string input = Console.ReadLine() ?? string.Empty;
            if (input.Trim().ToLower() == "keluar") return -1;
            if (double.TryParse(input, out double nilai) && nilai > 0)
                return nilai;
            Console.WriteLine(ResponInputSalah(random));
        }
    }

    static double HitungRPM(double hipotenusa)
    {
        return (hipotenusa / (2 * Math.PI)) * 60;
    }

    static double HitungLuasLingkaran(double hipotenusa)
    {
        return Math.PI * hipotenusa * hipotenusa;
    }

    static string ResponRPM(double rpm, Random random)
    {
        string[] respon = new[] {
            $"Hasil RPM dari hipotenusa: {rpm:F2} putaran per menit! Mantap, kecepatannya bisa buat balapan!",
            $"RPM-nya adalah {rpm:F2}. Coba bandingkan dengan roda sepeda kamu, siapa tahu lebih cepat!",
            $"Kalkulasi selesai! RPM: {rpm:F2}. Ini sering dipakai untuk mesin dan alat teknik, lho.",
            $"RPM yang kamu dapat: {rpm:F2}. Semakin besar hipotenusa, semakin cepat putarannya!",
            $"Wow, RPM-nya {rpm:F2}! Sudah siap jadi ahli mesin?"
        };
        return respon[random.Next(respon.Length)];
    }

    static string ResponLuas(double luas, double hipotenusa, Random random)
    {
        string[] respon = new[] {
            $"Luas lingkaran dengan jari-jari {hipotenusa:F2} adalah {luas:F2} satuan luas. Bisa buat ilustrasi planet!",
            $"Hasil perhitungan: luas lingkaran = {luas:F2}. Lingkaran makin besar kalau hipotenusa makin panjang!",
            $"Luas lingkaran: {luas:F2}. Coba bayangkan lingkaran sebesar itu di dunia nyata!",
            $"Kalkulasi selesai! Luas lingkaran dengan jari-jari {hipotenusa:F2} adalah {luas:F2}.",
            $"Luas lingkaranmu: {luas:F2}. Siap menggambar lingkaran super besar?"
        };
        return respon[random.Next(respon.Length)];
    }

    static string ResponInputSalah(Random random)
    {
        string[] respon = new[] {
            "Input kamu belum benar. Pastikan semua angka positif dan tidak kosong!",
            "Ups, ada yang salah dengan inputmu. Coba cek lagi, ya!",
            "Hmm, sepertinya ada kesalahan. Masukkan angka positif saja!",
            "Input tidak valid. Yuk, masukkan angka yang benar supaya kalkulator bisa bekerja!",
            "Cek lagi inputmu, jangan sampai ada yang kosong atau bukan angka positif."
        };
        return respon[random.Next(respon.Length)];
    }

    static void PenjelasanRumus(double panjang, double lebar, double hipotenusa, Random random)
    {
        string[] pembuka = new[] {
            "Halo teman-teman pelajar Indonesia! Samuel di sini, siap membantu kamu memahami rumus dengan cara yang asik!",
            "Hai sobat belajar! Samuel hadir untuk menjelaskan rumus dengan gaya santai dan mudah dipahami.",
            "Salam semangat dari Samuel! Yuk, kita kupas tuntas rumusnya bersama.",
            "Samuel siap menemani kamu belajar rumus hari ini. Simak penjelasannya, ya!",
            "Belajar bareng Samuel, pasti seru! Ini dia penjelasan rumusnya:"
        };
        Console.WriteLine("\nPenjelasan Rumus oleh AI Samuel");
        Console.WriteLine(pembuka[random.Next(pembuka.Length)]);
        Console.WriteLine();
        Console.WriteLine("Hipotenusa itu apa sih? Bayangkan segitiga siku-siku, sisi miringnya itu namanya hipotenusa.");
        Console.WriteLine("Rumusnya: Hipotenusa = akar dari (panjang^2 + lebar^2)");
        Console.WriteLine($"Contoh: panjang = {panjang:F2}, lebar = {lebar:F2}, jadi hipotenusa = {hipotenusa:F2}");
        Console.WriteLine();
        Console.WriteLine("RPM (Revolutions Per Minute)");
        Console.WriteLine("RPM = (hipotenusa / (2 x π)) x 60");
        Console.WriteLine("Artinya, kita anggap hipotenusa sebagai sudut putar (theta) dalam radian, lalu dikonversi ke putaran per menit.");
        Console.WriteLine("Cocok banget buat yang suka otomotif, mesin, atau sekadar ingin tahu cara kerja roda!");
        Console.WriteLine();
        Console.WriteLine("Luas Lingkaran");
        Console.WriteLine("Luas = π x (hipotenusa^2)");
        Console.WriteLine("Di sini, hipotenusa dianggap sebagai jari-jari lingkaran. Semakin besar hipotenusa, semakin luas lingkaran yang kamu dapat!");
        Console.WriteLine();
        string[] tips = new[] {
            "Tips Samuel: Jangan takut untuk eksplorasi rumus! Kalau bingung, tanya saja ke AI Samuel.",
            "Ingat, belajar itu seru kalau kamu menikmati prosesnya. Jangan ragu bertanya!",
            "Semangat terus, jadikan rumus ini sebagai alat untuk memahami dunia di sekitarmu.",
            "Jangan lupa, setiap rumus punya cerita! Eksplorasi dan temukan keunikanmu sendiri.",
            "Belajar bersama Samuel, pasti makin paham dan makin semangat!"
        };
        Console.WriteLine(tips[random.Next(tips.Length)]);
        Console.WriteLine("Salam interaktif dari Samuel, AI asli Indonesia!");
    }
}