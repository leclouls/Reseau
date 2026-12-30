using System.Text;

public static class Identifier
{
    public static string Clean(string identifier)
    {
        var sb = new StringBuilder();
        bool majusculeSuivante = false;

        foreach (char i in identifier)
        {
            if (char.IsWhiteSpace(i))
            {
                sb.Append('_');
            }
            else if (char.IsControl(i))
            {
                sb.Append("CTRL");
            }
            else if (i == '-')              // AVANT le test IsLetter
            {
                majusculeSuivante = true;
            }
            else if (!char.IsLetter(i) || (i >= 'α' && i <= 'ω'))
            {
                // supprimé
            }
            else if (!char.IsLetter(i))
            {
                // supprimé
            }
            else if (majusculeSuivante)     // AVANT le else final
            {
                sb.Append(char.ToUpper(i));
                majusculeSuivante = false;
            }
            else
            {
                sb.Append(i);
            }
        }
        
        return sb.ToString();
    }
}
