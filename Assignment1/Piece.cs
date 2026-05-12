namespace Assignment1
{
    public class Piece
    {
        private string title;
        private Composer composer;
        private string catalogue;

        public Piece(string title, Composer composer, string catalogue)
        {
            this.title = title;
            this.composer = composer;
            this.catalogue = catalogue;
        }

        public Piece(string title, string composerName, string catalogue)
        {
            this.title = title;
            this.catalogue = catalogue;

            string[] cut = composerName.Split(' ', StringSplitOptions.RemoveEmptyEntries);
            string firstName = cut.Length > 0 ? cut[0] : string.Empty;
            string lastName = cut.Length > 1 ? cut[1] : string.Empty;

            composer = new Composer(firstName, lastName);
        }

        public string GetTitle()
        {
            return title;
        }

        public string GetComposer()
        {
            return composer.GetName();
        }
    }
}
