public static class DifferenceOfSquares
{
    //Somme de Gauss
    public static int CalculateSquareOfSum(int max)
        => (max*(max+1)/2)*(max*(max+1)/2);
    
    //Somme des n premiers carrés
    public static int CalculateSumOfSquares(int max)
        => (max*(max+1)*(2*max+1))/6;

    public static int CalculateDifferenceOfSquares(int max)
        => CalculateSquareOfSum(max)-CalculateSumOfSquares(max);
    
}