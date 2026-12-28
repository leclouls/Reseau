public static class DifferenceOfSquares
{
    public static int CalculateSquareOfSum(int max)
    {
        int somme = 0;
        for(int i=1; i<=max; i++){
            somme += i;
        }
        return somme*somme;
    }

    public static int CalculateSumOfSquares(int max)
    {
        int somme = 0;
        for(int i=1; i<=max; i++){
            somme += (i*i);
        }
        return somme;
    }

    public static int CalculateDifferenceOfSquares(int max)
    {
        return CalculateSquareOfSum(max)-CalculateSumOfSquares(max);
    }
}