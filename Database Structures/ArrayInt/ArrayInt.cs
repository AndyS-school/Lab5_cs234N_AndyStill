using System;
using System.Collections.Generic;

// Created by Katie Sullivan
// 4/7/23
// Data Structures

namespace ArrayIntDriver;

class ArrayInt
{
    #region Fields
    private int?[] _intArray; // Nullable int so that an empty value is not 0
    private int _size; // Holds the size of the array
    #endregion
    #region Constructors
    public ArrayInt()
    {
        _intArray = new int?[10];
        _size = 10;
    }
    public ArrayInt(int size)
    {
        _intArray = new int?[size];
        _size = size;
    }
    #endregion
    #region Basic Lab Specification
    public int GetSize()
    {
        // Return the size of the array
        return _size;
    }

    public void Resize(int size)
    {
    }

    public void Append(int value)
    {
        _intArray[_intArray.Length] = value;
    }

    public int GetLast()
    {
        return 7;
    }

    public void DeleteLast()
    {
    }

    public string ListElements()
    {
        return "dummy string";
    }

    public void InsertAt(int index, int value)
    {
    }

    public int RemoveAt(int index)
    {
        return 7;
    }

    public bool Find(int value)
    {
        return false;
    }

    public bool FindRemove(int value)
    {
        return false;
    }

    public int FindLargest()
    {
        return 7;
    }

    public void RemoveLargest()
    {
    }
    #endregion
}