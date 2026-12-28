public static class LineUp
{
    public static string Format(string name, int number)
    {
        string finish;
        
        if(number%10 == 1 && number%100 !=11 ){
            finish = "st";
        } else if (number%10 == 2 && number%100 !=12 ){
            finish = "nd";
        } else if (number%10 == 3 && number%100 !=13 ){
            finish = "rd";
        } else{
            finish = "th";
        }
        return $"{name}, you are the {number}{finish} customer we serve today. Thank you!";
    }
}
