using AlgorythmsLab.Benchmark;
using System;

namespace AlgorythmsLab.Algorithms;

public class Matrix
{
    public int[,] Content { get; }
    public int Rows { get; }
    public int Columns { get; }

    public Matrix(int[,] matrix)
    {
        Content = matrix ?? throw new ArgumentNullException(nameof(matrix));
        Rows = matrix.GetLength(0);
        Columns = matrix.GetLength(1);

        if (Rows == 0 || Columns == 0)
            throw new ArgumentException("Matrix cannot have zero dimensions");
    }
}
public class MatrixMultiplicationTask : ITask
{
    private readonly Matrix _leftMatrix;
    private readonly Matrix _rightMatrix;

    public MatrixMultiplicationTask(Matrix leftMatrix, Matrix rightMatrix)
    {
        _leftMatrix = leftMatrix ?? throw new ArgumentNullException(nameof(leftMatrix));
        _rightMatrix = rightMatrix ?? throw new ArgumentNullException(nameof(rightMatrix));
        if (_leftMatrix.Columns != _rightMatrix.Rows)
            throw new ArgumentException("Matrices dimensions are incompatible for multiplication");
    }

    public void Run()
    {
        var result = MatrixOperations.Multiply(_leftMatrix, _rightMatrix);
    }

    public static class MatrixOperations
    {
        public static Matrix Multiply(Matrix left, Matrix right)
        {
            var leftArray = left.Content;
            var rightArray = right.Content;

            var rowsLeft = left.Rows;
            var colsLeft = left.Columns;
            var colsRight = right.Columns;

            var resultArray = new int[rowsLeft, colsRight];

            for (var rowIndex = 0; rowIndex < rowsLeft; rowIndex++)
            {
                for (var colIndex = 0; colIndex < colsRight; colIndex++)
                {
                    var sum = 0;
                    for (var innerIndex = 0; innerIndex < colsLeft; innerIndex++)
                    {
                        sum += leftArray[rowIndex, innerIndex] * rightArray[innerIndex, colIndex];
                    }
                    resultArray[rowIndex, colIndex] = sum;
                }
            }

            return new Matrix(resultArray);
        }
    }
}