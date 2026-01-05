public enum taskTypeNumbers
{
    FindGameObject = 0,
    OpenTheLocked = 1,
    CryptoGram = 2,
    Puzzle = 3,
    GuestBook = 4,
    FixLight = 5,
}
public enum InteractableObjectType
{
    miniGame,
    door,
    voteButton,
    corpse,
    guestBook,
    vent,
    fixLight
}
public class GuestBookInfo
{
    public int inGameId = -1;
    public int characterCode = -1;
    public bool isDead = false;
}
public interface IInteractable 
{
    
    public void ActivateCorrespondingUIButton(CharacterUIHandler characterUIHandler,PlayerBehaviour playerHandler);
    public void DeactivateCorrespondingUIButton(CharacterUIHandler characterUIHandler, PlayerBehaviour playerHandler);

}
public interface IAIInteractable
{
    public void AIInteract();
}
