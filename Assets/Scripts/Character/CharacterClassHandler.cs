
using UnityEngine;

public class CharacterClassHandler : MonoBehaviour
{
    private CharacterData characterData;

    public void Initialize(CharacterData data)
    {
        if (data == null)
        {
            Debug.LogError("CharacterData is null!");
            return;
        }

        characterData = data;

        switch (characterData.classType)
        {
            case CharacterClassType.Mage:
                break;

            case CharacterClassType.Fighter:
                break;

            case CharacterClassType.Shooter:
                break;
        }
    }
}
