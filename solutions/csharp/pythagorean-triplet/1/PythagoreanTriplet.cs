public static class PythagoreanTriplet
{
    public static IEnumerable<(int a, int b, int c)> TripletsWithSum(int sum)
    {
        int a=0, b=1, c=sum, d;

        
        for(a=0; a<b; a++){
            for(b=1; b<sum; b++){
                c = sum-(a+b);
                if ((a*a + b*b == c*c) && (a<b) && (b<c) && (a+b+c == sum)){
                    yield return (a, b, c);
                }
            }
        }    
    }
}