using System.Diagnostics;
using System.Security.Cryptography;
using System.Text;

namespace encryptos_cs;

class Program {
    static SHA256 sha256Hash = SHA256.Create();

    static void Main(string[] args) {
        Demo();
    }

    static string ByteToBase64String(byte[] byteArray) {
        return Convert.ToBase64String(byteArray);
    }

    static byte[] Base64StringToByte(string base64String) {
        return Convert.FromBase64String(base64String);
    }
    static byte[] ByteArrayXor(byte[] arrayOne, byte[] arrayTwo, bool debug = false) {
        byte[] cipheredByteArray = new byte[arrayOne.Length];

        if (arrayOne.Length != arrayTwo.Length) {
            Console.WriteLine($"ByteArrayXor() cannot work with inequal array lengths. Empty byte array returned.");
            return cipheredByteArray;
        }

        for (int i = 0; i < arrayOne.Length; i++) {
            if (debug) Console.WriteLine($"ByteArrayXor - {arrayOne[i] ^ arrayTwo[i]}\n             - {arrayOne[i]}\n             - {arrayTwo[i]}");
            cipheredByteArray[i] = Convert.ToByte(arrayOne[i] ^ arrayTwo[i]);
        }

        return cipheredByteArray;
    }

    static byte[] HashStringSHA256(string text) {
        return sha256Hash.ComputeHash(Encoding.UTF8.GetBytes(text));
    }

    static byte[] KeyGenerator(int requiredLength, string password, bool debug = false) {
        /*
        A HASH egy nem visszafordítható függvény. Amit kiad, nem köthető vissza a bemeneteli értékhez. 
        Emellett van olyan tulajdonsága is (bár ez a függvénye válogatja), hogy felettéb kaotikus. 
        A legkisebb változtatás is teljesen más értéket ad vissza.
        */

        // Listába gyűjtöm a hash byte-jait
        List<byte> listKey = new List<byte>();
        byte[] hashedPassword;
        int counter = 0;

        // gyűjtöm a byte-okat
        while (!(listKey.Count >= requiredLength)) {

            hashedPassword = HashStringSHA256(password + Convert.ToString(counter));

            foreach (byte value in hashedPassword) {
                listKey.Add(value);
                if (debug) Console.WriteLine(Convert.ToString($"Value added to listKey: {Convert.ToString(value, toBase: 2)}"));
            }
            if (debug) {
                foreach (byte value in listKey) {
                    Console.WriteLine($"listKey: {Convert.ToString(value)}");
                }
            }

            counter++;
        }

        // Csak annyit adok vissza, amennyit kell.
        byte[] key = new byte[requiredLength];

        for (int i = 0; i < requiredLength; i++) {
            key[i] = listKey[i];
            if (debug) Console.WriteLine($"Conversion: {Convert.ToString(listKey[i], toBase: 2)} at index: {i}");
        }

        return key;



    }

    static byte[] BadKeyGenerator(int requiredLength, string password, bool debug = false) {
        // Ez egy példa a ROSSZ kulcs generálásra. Itt csak fogom a kulcsot és többször fűzöm össsze, semmilyen változtatási próbálkozással. Ez majd ismétlődő mintához fog vezetni.

        List<byte> listKey = new List<byte>();
        byte[] plainPassword;
        int counter = 0;

        while (!(listKey.Count >= requiredLength)) {

            plainPassword = Encoding.ASCII.GetBytes(password);

            foreach (byte value in plainPassword) {
                listKey.Add(value);
                if (debug) Console.WriteLine(Convert.ToString($"Value added to listKey: {Convert.ToString(value, toBase: 2)}"));
            }
            if (debug) {
                foreach (byte value in listKey) {
                    Console.WriteLine($"listKey: {Convert.ToString(value)}");
                }
            }

            counter++;
        }

        byte[] key = new byte[requiredLength];

        for (int i = 0; i < requiredLength; i++) {
            key[i] = listKey[i];
            if (debug) Console.WriteLine($"Conversion: {Convert.ToString(listKey[i], toBase: 2)} at index: {i}");
        }

        return key;
    }


    static void Demo() {
        int key = 0b1001; // 9
        int stuff = 0b1010; // 10
        //            0011 -> 3 = xorCipher
        //        xor 1001
        //        --------
        //            1010 -> 10 = stuff
        int xorCipher = stuff ^ key;

        Console.WriteLine(xorCipher);       // 3
        Console.WriteLine(xorCipher ^ key); // 10

        // ----------
        // byte array-ekkel az Xor operációkat könnyebb végrehajtani és kevesebb konverziós lépést vesznek igénybe.

        byte[] text = Encoding.ASCII.GetBytes("Hello World!");
        byte[] textKey = Encoding.ASCII.GetBytes("ByeByeWorld!");
        byte[] textCiphered = ByteArrayXor(text, textKey); //Ahol megegyezik az információ, ott minden 0. Itt pl. ahol a "World!" részlet van, ott mindkét adat megegyezik. Az XOR csak akkor add vissza igazat, amikor a két érték eltér egymástól.

        Console.Write("\nCiphered byte array: ");
        foreach (byte value in textCiphered) {
            Console.Write($"{value} ");
        }

        // HASHELÉS (SHA256)
        Console.Write($"\nHASH byte array: ");
        foreach (byte value in HashStringSHA256("Hello World!")) {
            Console.Write(Convert.ToString(value, toBase: 16));
        }

        // Kulcs generátor teszt:
        Console.Write("\nKeyGenerator teszt: ");
        Console.WriteLine($"Input values: {"I welcome the World!".Length}, Hello World!");
        foreach (byte value in KeyGenerator("I welcome the World!".Length, "Hello World!")) {
            Console.Write(value);
        }


        // Maga a dolog:
        byte[] theData = Encoding.ASCII.GetBytes("01234567890123456789012345678901234567890123456789012345678901234567890123456789012345678901234567890123456789012345678901234567890123456789012345678901234567890123456789012345678901234567890123456789012345678901234567890123456789012345678901234567890123456789012345678901234567890123456789012345678901234567890123456789012345678901234567890123456789012345678901234567890123456789012345678901234567890123456789012345678901234567890123456789012345678901234567890123456789012345678901234567890123456789012345678901234567890123456789012345678901234567890123456789012345678901234567890123456789012345678901234567890123456789012345678901234567890123456789012345678901234567890123456789012345678901234567890123456789");
        string elPasswordo = "applebafflehyperkettle";

        Console.WriteLine("\n\n[MAGA A DOLOG] Titkosítás (gyenge, de jó tanulni. Nincs benne ismétlődő minta):");
        string cipheredDoohickey = ByteToBase64String(ByteArrayXor(theData, KeyGenerator(theData.Length, elPasswordo)));
        Console.WriteLine(cipheredDoohickey);

        Console.WriteLine("\n[MAGA A DOLOG] Összevetésnek az információ csak XOR-ezve van egy rémesen egyszerű kulcs generátorral (olyan haszontalan, mint ragasztóval bezárni az ajtót:");
        Console.WriteLine(ByteToBase64String(ByteArrayXor(theData, BadKeyGenerator(theData.Length, elPasswordo))));

        Console.WriteLine("\n[MAGA A DOLOG] Összevetésnek az információ egyszerűen base64 stringbe átírva (nincs titkosítás):");
        Console.WriteLine(ByteToBase64String(theData));

        Console.WriteLine("\n[MAGA A DOLOG] Feloldás (a simán gyenge titkosításból):");
        byte[] retrievedCipheredDoohickey = Base64StringToByte(cipheredDoohickey);
        retrievedCipheredDoohickey = ByteArrayXor(retrievedCipheredDoohickey, KeyGenerator(retrievedCipheredDoohickey.Length, elPasswordo));
        Console.WriteLine(Encoding.ASCII.GetChars(retrievedCipheredDoohickey));

        Console.WriteLine($"\nHasznált jelszó: {elPasswordo}");


    }
}