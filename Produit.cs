class Produit {
    private string? codeArticle;
    private string? designation;
    private double prix;
    public Produit(string code, string nom, double px) {
        this.codeArticle = code;
        this.designation = nom;
        this.prix = px;
    }
    public string GetCodeArticle() {
        return codeArticle;
    }
    public string GetDesignation() {
        return designation;
    }
    public double GetPrix() {
        return prix;
    }
    public void SetCodeArticle(string code) {
        this.codeArticle = code;
    }
    public void SetDesignation(string nom) {
        this.designation = nom;
    }
    public void SetPrix(double px) {
        this.prix = px;
    }
    public override string ToString()
    {
        return $"Code: {codeArticle}, Designation: {designation}, Prix: {prix}";
    }
    public override int GetHashCode()
    {
        return codeArticle.GetHashCode(); 
    }

}