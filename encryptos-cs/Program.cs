using System.Collections;
using System.Diagnostics.Tracing;
using System.Runtime.Intrinsics.Arm;
using System.Security.Cryptography;
using System.Text;

namespace encryptos_cs;

class Program
{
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
        // az xor operáció működik-e byte array-en

        BitArray text =  new BitArray(Encoding.UTF8.GetBytes("Hello World!"));
        BitArray textKey = new BitArray(Encoding.UTF8.GetBytes("ByeByeWorld!"));
        BitArray textCiphered = new BitArray(Encoding.UTF8.GetBytes("Hello World!"));

        BitArray testArray = new BitArray(5);
        PrintBitArray(testArray);

        textCiphered.Xor(textKey); // ez nagyon zavarosan működik nekem.
        PrintBitArray(text);
        PrintBitArray(textKey);
        PrintBitArray(textCiphered);

        // Console.WriteLine("\nMy XOR function");

        // textCiphered = MyXor(text, textKey);
        // PrintBitArray(text);
        // PrintBitArray(textKey);
        // PrintBitArray(textCiphered);



    }
    
    // static BitArray MyXor(BitArray BAa, BitArray BAb) {
        
    //     if (BAa.Length != BAb.Length) {
    //         return new BitArray(1);
    //     }

    //     BitArray xorBitArray = new BitArray(BAa.Length);
        
    //     int index = 0;
    //     foreach (bool bit in BAa) {
    //         if (bit == BAb[index]) {
    //             xorBitArray[index] = false;
    //         }
    //         else {
    //             xorBitArray[index] = true;
    //         }
    //         index++;
    //     }

    //     return xorBitArray;

    // }

    static void PrintBitArray(BitArray arrayOfBits) {
        foreach (bool value in arrayOfBits) {
            if (value) Console.Write('1');
            else Console.Write('0');
        }
        Console.Write('\n');
    }

    
}