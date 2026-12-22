using System;
using System.Collections.Generic;
using System.Text;

namespace Homework
{
    // Реалізуйте клас "Матриця". Реалізуйте конструктори та методи класу для введення даних,
    // виведення даних, підрахунку максимуму, підрахунку мінімуму. Використовуйте механізм перевантаження методів.
    class Matrix
    {
        required public int[,] matrix { get; set; }

        public void Fill(int minValue = 0, int maxValue = 10)
        {
            for (int i = 0; i < matrix.GetLength(0); i++)
            {
                for (int j = 0; j < matrix.GetLength(1); j++)
                {
                    matrix[i, j] = new Random().Next(minValue, maxValue);
                }
            }
        }

        public void Show()
        {
            for (int i = 0; i < matrix.GetLength(0); i++)
            {
                for (int j = 0; j < matrix.GetLength(1); j++)
                {
                    Console.Write($"{matrix[i, j],-4}");
                }
                Console.WriteLine();
            }
            Console.WriteLine();
        }

        public int Min
        {
            get
            {
                int min = matrix[0, 0];

                for (int i = 0; i < matrix.GetLength(0); i++)
                {
                    for (int j = 0; j < matrix.GetLength(1); j++)
                    {
                        if (matrix[i, j] < min)
                        {
                            min = matrix[i, j];
                        }
                    }
                }

                return min;
            }
        }
        public static int MinOf(Matrix A, Matrix B)
        {
            return Math.Min(A.Min, B.Min);
        }

        public int Max
        {
            get
            {
                int max = matrix[0, 0];

                for (int i = 0; i < matrix.GetLength(0); i++)
                {
                    for (int j = 0; j < matrix.GetLength(1); j++)
                    {
                        if (matrix[i, j] > max)
                        {
                            max = matrix[i, j];
                        }
                    }
                }

                return max;
            }
        }
        public static int MaxOf(Matrix A, Matrix B)
        {
            return Math.Max(A.Max, B.Max);
        }

        public static Matrix operator *(Matrix A, int n)
        {
            int[,] a = A.matrix; 
            int[,] b = new int[a.GetLength(0), a.GetLength(1)];

            for (int i = 0; i < b.GetLength(0); i++)
            {
                for (int j = 0; j < b.GetLength(1); j++)
                {
                    b[i, j] = a[i, j] * n;
                }
            }
            
            return new Matrix{ matrix = b};
        }

        public static Matrix operator +(Matrix A, Matrix B)
        {
            int[,] a = A.matrix, b = B.matrix;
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

            return new Matrix{ matrix = c };
        }

        public static Matrix operator -(Matrix A, Matrix B)
        {
            int[,] a = A.matrix, b = B.matrix;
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
                    c[i, j] = a[i, j] - b[i, j];
                }
            }

            return new Matrix{ matrix = c };
        }

        public static Matrix operator *(Matrix A, Matrix B)
        {
            int[,] a = A.matrix, b = B.matrix;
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

            return new Matrix{ matrix = c };
        }
    }

    // Створіть клас "Вектор". Реалізуйте методи для додавання, віднімання та скалярного добутку двох векторів.
    // Перевантажте методи для роботи як з одновимірними векторами, так і з двовимірними векторами (матрицями).
    // Програма має передбачати можливість роботи з векторами різної довжини.
    class Vector
    {   
        static public int[] Add(int[] a, int[] b)
        {
            int[] c, L; int l, s;
            if (a.Length > b.Length)
            {
                l = a.Length; s = b.Length; L = a;
            }
            else
            {
                l = b.Length; s = a.Length; L = b;
            }

            c = new int[l];
            for (int i = 0; i < s; i++)
            {
                c[i] = a[i] + b[i];
            }
            for (int i = s; i < l; i++)
            {
                c[i] = L[i];
            }

            return c;
        }

        static public int[,] Add(int[,] a, int[,] b)
        {
            Matrix A = new() { matrix = a };
            Matrix B = new() { matrix = b };

            Matrix C = A + B;

            return C.matrix;
        }

        static public int[] Subtract(int[] a, int[] b)
        {
            int[] c, L; int l, s;
            if (a.Length > b.Length)
            {
                l = a.Length; s = b.Length; L = a;
            }
            else
            {
                l = b.Length; s = a.Length; L = b;
            }

            c = new int[l];
            for (int i = 0; i < s; i++)
            {
                c[i] = a[i] - b[i];
            }
            for (int i = s; i < l; i++)
            {
                c[i] = (a.Length > b.Length) ? L[i] : -L[i];
            }

            return c;
        }

        static public int[,] Subtract(int[,] a, int[,] b)
        {
            Matrix A = new() { matrix = a };
            Matrix B = new() { matrix = b };

            Matrix C = A - B;

            return C.matrix;
        }

        static public int Multiply(int[] a, int[] b)
        {
            int sum = 0;

            for (int i = 0; i < Math.Min(a.Length, b.Length); i++)
            {
                sum += a[i] * b[i];
            }

            return sum;
        }

        public static int Multiply(int[,] a, int[,] b)
        {
            if (a.GetLength(0) != b.GetLength(0) || a.GetLength(1) != b.GetLength(1))
            {
                throw new ArgumentException("Dimensions do not match");
            }

            int sum = 0;

            for (int i = 0; i < a.GetLength(0); i++)
            {
                for (int j = 0; j < a.GetLength(1); j++)
                {
                    sum += a[i, j] * b[i, j];
                }
            }

            return sum;
        }
    }
}
