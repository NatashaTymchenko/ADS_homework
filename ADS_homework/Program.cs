using System;

namespace SLAE_LUP
{
    public class Equation
    {
        double[][] A, L, U;
        double[] B, x, y;
        int[] P;

        private void LUP()
        {
            int n = A.Length;
            L = new double[n][];
            U = new double[n][];
            P = new int[n];
            double[][] tempA = new double[n][];

            for (int i = 0; i < n; i++)
            {
                L[i] = new double[n];
                U[i] = new double[n];
                tempA[i] = new double[n];
                Array.Copy(this.A[i], tempA[i], n);
                P[i] = i;
            }

            for (int i = 0; i < n; i++)
            {
                double max = 0;
                int pos = i;

                for (int k = i; k < n; k++)
                {
                    if (Math.Abs(tempA[k][i]) > max)
                    {
                        max = Math.Abs(tempA[k][i]);
                        pos = k;
                    }
                }

                int temp = P[i];
                P[i] = P[pos];
                P[pos] = temp;

                for (int k = 0; k < n; k++)
                {
                    double temp2 = tempA[i][k];
                    tempA[i][k] = tempA[pos][k];
                    tempA[pos][k] = temp2;
                }

                for (int k = i + 1; k < n; k++)
                {
                    tempA[k][i] = tempA[k][i] / tempA[i][i];
                    for (int j = i + 1; j < n; j++)
                    {
                        tempA[k][j] = tempA[k][j] - tempA[k][i] * tempA[i][j];
                    }
                }
            }

            for (int i = 0; i < n; i++)
            {
                for (int j = i; j < n; j++)
                {
                    U[i][j] = tempA[i][j];
                }
            }

            for (int i = 0; i < n; i++)
            {
                for (int j = i; j >= 0; j--)
                {
                    if (i == j)
                        L[i][j] = 1;
                    else
                        L[i][j] = tempA[i][j];
                }
            }
        }

        private void SolveSystem()
        {
            int n = B.Length;
            x = new double[n];
            y = new double[n];

            for (int i = 0; i < n; i++)
            {
                for (int j = 0; j < i; j++)
                {
                    y[i] = y[i] + L[i][j] * y[j];
                }
                y[i] = B[P[i]] - y[i];
            }

            for (int i = n - 1; i >= 0; i--)
            {
                double sum = 0;
                for (int j = i + 1; j < n; j++)
                {
                    sum = sum + U[i][j] * x[j];
                }
                x[i] = (y[i] - sum) / U[i][i];
            }
        }

        private void Input()
        {
            Console.Write("Enter number of equations: ");
            int n = int.Parse(Console.ReadLine());
            A = new double[n][];
            B = new double[n];

            for (int i = 0; i < n; i++)
            {
                A[i] = new double[n];
                Console.WriteLine($"Enter coefficients of {i + 1} equation:");
                for (int j = 0; j < n; j++)
                {
                    Console.Write($"x{j + 1}: ");
                    A[i][j] = double.Parse(Console.ReadLine());
                }
                Console.Write($"b{i + 1}: ");
                B[i] = double.Parse(Console.ReadLine());
            }
            Console.WriteLine();
        }

        private void OutputMatrix(double[] mas, string title)
        {
            Console.WriteLine(title);
            for (int i = 0; i < mas.Length; i++)
            {
                Console.WriteLine($"{mas[i],10:F2}");
            }
            Console.WriteLine();
        }

        private void OutputMatrix(double[][] mas, string title)
        {
            Console.WriteLine(title);
            for (int i = 0; i < mas.Length; i++)
            {
                for (int j = 0; j < mas[i].Length; j++)
                {
                    Console.Write($"{mas[i][j],10:F2}");
                }
                Console.WriteLine();
            }
            Console.WriteLine();
        }

        private void OutputMatrix(int[] mas, string title)
        {
            Console.WriteLine(title);
            for (int i = 0; i < mas.Length; i++)
            {
                Console.WriteLine(mas[i]);
            }
            Console.WriteLine();
        }

        private void OutputEquations()
        {
            Console.WriteLine("System of equations: ");
            int n = B.Length;
            for (int i = 0; i < n; i++)
            {
                for (int j = 0; j < n; j++)
                {
                    Console.Write($"{A[i][j],+7:F2}x{j + 1} ");
                }
                Console.WriteLine($" = {B[i],7:F2}");
            }
            Console.WriteLine();
        }

        public void Execute()
        {
            Input();
            OutputEquations();
            LUP();
            SolveSystem();
            OutputMatrix(L, "L matrix:");
            OutputMatrix(U, "U matrix:");
            OutputMatrix(P, "P matrix:");
            OutputMatrix(y, "y matrix:");
            OutputMatrix(x, "x matrix:");
        }
    }

    class Program
    {
        static void Main(string[] args)
        {
            Equation eq = new Equation();
            eq.Execute();
        }
    }
}