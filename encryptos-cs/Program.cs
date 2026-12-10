using System.Collections;
using System.Diagnostics.Tracing;
using System.Runtime.Intrinsics.Arm;
using System.Security.Cryptography;
using System.Text;
using System.Threading.Tasks.Dataflow;

namespace encryptos_cs;

class Program
{
    static SHA256 sha256Hash = SHA256.Create();
    static void Main(string[] args)
    {
        Demo();
    }

    static void Demo() {
        int key   = 0b1001; // 9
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

        byte[] text =  Encoding.ASCII.GetBytes("Hello World!");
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
        
        }

    static byte[] ByteArrayXor(byte[] arrayOne, byte[] arrayTwo, bool debug = false) {
        byte[] cipheredByteArray = new byte[arrayOne.Length];
        
        if (arrayOne.Length != arrayTwo.Length) {
            Console.WriteLine($"ByteArrayXor() cannot work with inequal array lengths. Empty byte array returned.");
            return cipheredByteArray;
        }
        
        for (int i = 0; i < arrayOne.Length; i++) {
            if (debug) Console.WriteLine($"ByteArrayXor - {arrayOne[i] ^  arrayTwo[i]}\n             - {arrayOne[i]}\n             - {arrayTwo[i]}");
            cipheredByteArray[i] = Convert.ToByte(arrayOne[i] ^  arrayTwo[i]);
        }
        
        return cipheredByteArray;
    }
    
    static byte[] HashStringSHA256(string text) {
        return sha256Hash.ComputeHash(Encoding.UTF8.GetBytes(text));
    }
}