namespace Assignment1
{
    public class Composer
    {
        private string firstName;
        private string lastName;

        public Composer(string firstName, string lastName)
        {
            this.firstName = firstName;
            this.lastName = lastName;
        }

        public string GetName()
        {
            return firstName + " " + lastName;
        }

        public void SetName(string firstName, string lastName)
        {
            if (ValidName(firstName) && ValidName(lastName))
            {
                this.firstName = firstName;
                this.lastName = lastName;
            }
        }

        private bool ValidName(string name)
        {
            if (string.IsNullOrWhiteSpace(name))
            {
                return false;
            }

            name = name.Trim();

            if (!char.IsUpper(name[0]))
            {
                return false;
            }

            for (int i = 1; i < name.Length; i++)
            {
                if (!char.IsLower(name[i]))
                {
                    return false;
                }
            }

            foreach (char item in name)
            {
                if (char.IsLetter(item))
                {
                    continue;
                }

                return false;
            }

            return true;
        }
    }
}
