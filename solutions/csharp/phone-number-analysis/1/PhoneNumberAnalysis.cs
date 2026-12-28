public static class PhoneNumber
{
    public static (bool IsNewYork, bool IsFake, string LocalNumber) Analyze(string phoneNumber)
    {
        (bool IsNewYork, bool IsFake, string LocalNumber) results = (false, false, "");
        
         if(phoneNumber.Split('-')[0] == "212"){
             results.IsNewYork = true;
         }
        if(phoneNumber.Split('-')[1] == "555"){
             results.IsFake = true;
         }
        results.LocalNumber = phoneNumber.Split('-')[2];

        return (results.IsNewYork, results.IsFake, results.LocalNumber);
    }

    public static bool IsFake((bool IsNewYork, bool IsFake, string LocalNumber) phoneNumberInfo)
    {
        return phoneNumberInfo.IsFake;
    }
}
