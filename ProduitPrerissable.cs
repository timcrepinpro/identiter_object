class ProduitPerissable : Produit {
    private int joursAvantPeremption;
    public ProduitPerissable(string c, string n, double p, int j): base(c, n, p) {
        this.joursAvantPeremption = j;
    }
    public int GetJoursAvantPeremption() {
        return joursAvantPeremption;
    }
    public void SetJoursAvantPeremption(int j) {
        this.joursAvantPeremption = j;
    }
    public override string ToString()
    {
        return $"Code:{base.ToString()} {joursAvantPeremption}";
    }
    
}