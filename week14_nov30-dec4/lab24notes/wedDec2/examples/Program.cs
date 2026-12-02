using System;
using System.IO;
using System.Collections.Generic;

//DO THIS: create a list of rectangles

//read from input file
try {
    using (StreamReader r = new StreamReader("dim.txt")) {
        while (!r.EndOfStream) {
            string line = r.ReadLine();
            //line is like "3 4"

            //process line
            string[] pieces = line.Split(' ');
            int len = Convert.ToInt32(pieces[0]);
            int wid = Convert.ToInt32(pieces[1]);

            //Do this: what to do with information?
        }
    }
}
catch (IOException) {
    //handle problems
}

//Do this: how to print all rectangles?
