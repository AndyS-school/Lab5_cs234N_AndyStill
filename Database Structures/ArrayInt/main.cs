/*
 * Directly transpiled from Jim Bailey's C++ driver for this assignment 
 */

using System;

namespace ArrayIntDriver
{
    class Driver
    {
        static void Main(string[] args)
        {
            // Uncomment test functions to run

            TestConstructor();
            //TestAppend();
            //TestMakeRoom();
            //TestInsertRemove();
            //TestFind();
            //TestFindLargest();
            //TestSetGet();
            //TestMixed();
            //TestThink();
        }

        static void TestConstructor()
        {
            const int DEFAULT = 10;
            const int OVERLOAD = 15;
            Console.Write("Testing default and overloaded constructors.\n");

            ArrayInt defaultSize = new ArrayInt();
            ArrayInt defineSize = new ArrayInt(OVERLOAD);

            Console.Write("Default size should be " + DEFAULT + " and is " + defaultSize.GetSize() + "\n");
            Console.Write("Overload size should be " + OVERLOAD + " and is " + defineSize.GetSize() + "\n");
            Console.Write("\n\n");
        }
    }
}
