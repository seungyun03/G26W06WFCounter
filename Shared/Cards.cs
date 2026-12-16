using System.IO;
namespace G26W06WFCounter;
public record Card(int Suit,int Value) {
    public Card(int number):this(number/13,number%13){}
    public string ImageName {
        get {
            string[] suits=["spades","diamonds","hearts","clubs"];
            string[] values=["ace","2","3","4","5","6","7","8","9","10","jack","queen","king"];
            return $"{values[Value]}_of_{suits[Suit]}{(Value>=10?"2":"")}.png";
        }
    }
}
public class CardModel {
    public List<Card> Cards {get;}=[];
    public void DealCards() {
        int[] deck=Enumerable.Range(0,52).ToArray();
        Random.Shared.Shuffle(deck);
        Cards.Clear();
        Cards.AddRange(deck.Take(5).Order().Select(n=>new Card(n)));
    }
}
