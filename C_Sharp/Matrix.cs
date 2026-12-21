using System;
using System.Collections.Generic;
using System.Text;

namespace C_Sharp
{
    internal class Matrix
    {
        Random rnd = new Random();

        public int[,] arr;

        public Matrix(int rows, int columns)
        {
            arr = new int[rows, columns];
        }

        public Matrix(int[,] arr)
        {
            this.arr = arr;
        }

        public void Fill(int minValue = 0, int maxValue = 10)
        {
            for (int i = 0; i < arr.GetLength(0); i++)
            {
                for (int j = 0; j < arr.GetLength(1); j++)
                {
                    arr[i, j] = rnd.Next(minValue, maxValue);
                }
            }
        }

        public void Show()
        {
            for (int i = 0; i < arr.GetLength(0); i++)
            {
                for (int j = 0; j < arr.GetLength(1); j++)
                {
                    Console.Write($"{arr[i, j],-4}");
                }
                Console.WriteLine();
            }
            Console.WriteLine();
        }

        public static Matrix operator *(Matrix A, int n)
        {
            int[,] a = A.arr; 
            int[,] b = new int[a.GetLength(0), a.GetLength(1)];

            for (int i = 0; i < b.GetLength(0); i++)
            {
                for (int j = 0; j < b.GetLength(1); j++)
                {
                    b[i, j] = a[i, j] * n;
                }
            }
            
            return new Matrix(b);
        }

        public static Matrix operator +(Matrix A, Matrix B)
        {
            int[,] a = A.arr, b = B.arr;
            int row = a.GetLength(0);
            int col = a.GetLength(1);

            if (row != b.GetLength(0) || col != b.GetLength(1))
            {
                throw new ArgumentException("Matrix dimensions do not match");
            }

            int[,] c = new int[row, col];

            for (int i = 0; i < row; i++)
            {
                for (int j = 0; j < col; j++)
                {
                    c[i, j] = a[i, j] + b[i, j];
                }
            }

            return new Matrix(c);
        }

        public static Matrix operator *(Matrix A, Matrix B)
        {
            int[,] a = A.arr, b = B.arr;
            int row = a.GetLength(0);
            int col = b.GetLength(1);
            int common = a.GetLength(1);

            if (common != b.GetLength(0))
            {
                throw new ArgumentException("Matrix dimensions do not match");
            }

            int[,] c = new int[row, col];

            for (int i = 0; i < row; i++)
            {
                for (int j = 0; j < col; j++)
                {
                    for (int k = 0; k < common; k++)
                    {
                        c[i, j] += a[i, k] * b[k, j];
                    }
                }
            }

            return new Matrix(c);
        }
    }
}
