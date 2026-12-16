using System.Diagnostics;
using System.Security.Cryptography;
using System.Text;

namespace encryptos_cs;

class Program {
    static SHA256 sha256Hash = SHA256.Create();

    static void Main(string[] args) {
            Demo();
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

    static byte[] KeyGenerator(int requiredLength, string password, bool debug=false) {
        /*
        A HASH egy nem visszafordítható függvény. Amit kiad, nem köthető vissza a bemeneteli értékhez. 
        Emellett van olyan tulajdonsága is (bár ez a függvénye válogatja), hogy felettéb kaotikus. 
        A legkisebb változtatás is teljesen más értéket ad vissza.
        */

        // Listába gyűjtöm a hash byte-jait (ez változó hosszúságú, így )
        List<byte> listKey = new List<byte>();
        byte[] hashedPassword;
        int counter = 0;

        // gyűjtöm a byte-okat
        while ( !(listKey.Count >= requiredLength)) {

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
        byte[] textCiphered;

        textCiphered = ByteArrayXor(text, textKey);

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
        Console.Write("\nKeyGenerator test: ");
        Console.WriteLine($"Input values: {"I welcome the World!".Length}, {"Hello World!"}\n");
        foreach (byte value in KeyGenerator("I welcome the World!".Length, "Hello World!")) {
            Console.Write(value);
        }

        Console.WriteLine();
        // Maga a dolog:
        byte[] theData = Encoding.ASCII.GetBytes("In secret I like evil cats and devilish bnuys.");
        string elPasswordo = "I HATE MILK";

        Console.WriteLine("[MAGA A DOLOG] Titkosítás:");
        byte[] cipheredDoohickey = ByteArrayXor(theData, KeyGenerator(theData.Length, elPasswordo));
        Console.WriteLine(Encoding.ASCII.GetChars(cipheredDoohickey));

        Console.WriteLine("[MAGA A DOLOG] Feloldás:");
        cipheredDoohickey = ByteArrayXor(cipheredDoohickey, KeyGenerator(cipheredDoohickey.Length, elPasswordo));
        Console.WriteLine(Encoding.ASCII.GetChars(cipheredDoohickey));

        Console.WriteLine($"Használt jelszó: {elPasswordo}");


    }
}