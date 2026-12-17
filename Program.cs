using System;
using System.IO;
using System.Text;


//**1**//

string papka = Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.Desktop),"Files","data"); // rabochi stolda File papkasi ichida yaratiliwi
Directory.CreateDirectory(papka);

string path = Path.Combine(papka,"notes.txt");
Console.Write("ismizni kiriting");
string name = Console.ReadLine();
Console.Write("bugun nimani urganding");
string learn = Console.ReadLine();
Console.Write("uzing savol tuz");
string question = Console.ReadLine();

using (StreamWriter yoz = new StreamWriter(path, false))
{
    yoz.WriteLine(name);
    yoz.WriteLine(learn);
    yoz.WriteLine(question);
}
using (StreamReader reader = new StreamReader(path))
{
    string line;
    while((line = reader.ReadLine()) != null)
    {
        Console.WriteLine(line);
    }
}

//**2**//

string decktop = Environment.GetFolderPath(Environment.SpecialFolder.Desktop);
string filefolder = Path.Combine(decktop,"Files");

string dataFolder = Path.Combine(filefolder,"data");
Directory.CreateDirectory(dataFolder);
string copyPath = Path.Combine(dataFolder,"copy.bin");
string sourcePath = Path.Combine(dataFolder,"source.bin");

string matn = "birinchi faylni nusxalaymiz";
byte[] bytes = Encoding.UTF8.GetBytes(matn);  // matnni utf 8 yordamida bayt arrayga aylantiriladi

using (FileStream sourse = new FileStream(
    sourcePath,
    FileMode.Create,
    FileAccess.Write))
    {
        sourse.Write(bytes,0,bytes.Length);
    }
    Console.WriteLine("sourse.bin fayli yaratildi");

        using (FileStream sourse = new FileStream(
            sourcePath,
            FileMode.Open,
            FileAccess.Read))
            {
        using (FileStream destination = new FileStream(
            sourcePath,
            FileMode.Create,
            FileAccess.Write))
        {
            byte[] buffer = new byte[4]; // buffer yaratiliwi
            int bytesRead; // uqilgan bayt sonini saqlaydi
            while((bytesRead = sourse.Read(buffer, 0, buffer.Length)) > 0)
            {
                destination.Write(buffer,0,bytesRead);
            }
        }
    }
    Console.WriteLine("fayl nusxalandi");

    string result = File.ReadAllText(copyPath);
    Console.WriteLine("copi qilinadigan fayl");

    FileInfo sourceInfo = new FileInfo(sourcePath);
        FileInfo copyInfo = new FileInfo(copyPath);

  
        Console.WriteLine("Source hajmi: " + sourceInfo.Length + " bayt"); // fayllarni hajmini chiqazamiz
        Console.WriteLine("Copy hajmi: " + copyInfo.Length + " bayt");

        Console.WriteLine("Fayllar saqlangan manzil:");
        Console.WriteLine(dataFolder);


