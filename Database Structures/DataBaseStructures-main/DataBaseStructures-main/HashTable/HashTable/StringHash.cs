using System;
using System.Collections.Generic;
using System.Collections.Specialized;
using System.Globalization;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace HashTable
{
    internal class StringHash
    {
        //constructor
        private string[] _hash;
        private string _empty = "_empty_";
        private string _deleted = "_deleted_";
        private int _arraySize;
        private int _count;

        public StringHash() { _hash = new string[11]; Array.Fill(_hash, _empty); }

        public StringHash(int size)
        {
            if (size < 11)
                _hash = new string[11];
            else
                _hash = new string[size];
            Array.Fill(_hash, _empty);
        }

        //base
        public int hashCode(string value)
        {
            int hashValue = 0;

            for (int i =0; i <value.Length; i++)
            {
                hashValue *= 128;

                hashValue += value[i];

                hashValue %= _arraySize;
            }

            return hashValue;
        }
        public void addItem(string value)
        {
            if (_count > _arraySize)
                throw new IndexOutOfRangeException("Hash table is too full");

            int targetIndex = hashCode(value);

            while (_hash[targetIndex] != _empty && _hash[targetIndex] != _deleted)
            {
                targetIndex++;

                if (targetIndex >= _arraySize)
                    targetIndex = 0;
            }

            _count++;

            _hash[targetIndex] = value;
        }

        public bool findItem(string value)
        {
            int index = hashCode(value);
            bool done = false;

            while (_hash[index] != _empty && !done)
            {
                if (_hash[index] == value)
                    done = true;
                else
                {
                    index++;
                    if (index >= _arraySize)
                        index = 0;
                }
            }
            return done;
        }

        public void removeItem(string value)
        {
            
        }

        public string displayTable()
        {
            return "";
        }
        //adv

        //think
    }
}