using System.Collections.Generic;
using UnityEngine;
using UnityEngine.InputSystem;

public class AudioManager : MonoBehaviour
{
	[SerializeField] AudioClip[] AudioClipList;
	[SerializeField] AudioSource SfxSource;
	[SerializeField] AudioSource TalkSource;
	Dictionary<string, Clip> AudioClips = new Dictionary<string, Clip>();
	Clip selectedClip;
	public float cooldown;
	private float timeElapsedd;

	enum Clip
	{
		Blow,
		Die,
		Ho,
		Jingle,
		Merry,
		Naughty,
		Impatient,
		Cheer,
		Unmerry
	}

	private void Awake()
	{
		InitAudio();
	}

	void InitAudio()
	{
		AudioClips.Add("Blow", Clip.Blow);
		AudioClips.Add("Die", Clip.Die);
		AudioClips.Add("Ho", Clip.Ho);
		AudioClips.Add("Jingle", Clip.Jingle);
		AudioClips.Add("Merry", Clip.Naughty);
		AudioClips.Add("Impatient", Clip.Impatient);
		AudioClips.Add("Cheer", Clip.Cheer);
		AudioClips.Add("Unmerry", Clip.Unmerry);
	
	}

	public AudioClip GetClip(string key)
	{
		Clip thisClip = AudioClips[key];
		return AudioClipList[(int)thisClip];
	}

	public void PlayClip(string key)
	{
		SfxSource.generator = GetClip(key);
		SfxSource.Play();
	}

	public void PlayRandomClip() 
	{
		SfxSource.generator = ListClip(Mathf.RoundToInt(Random.Range(0f, 8f)));
        SfxSource.Play();
    }

	public AudioClip ListClip(int index) 
	{
        AudioClip thisClip = AudioClipList[index];
		return thisClip;
    }

	public void Talk()
	{
		TalkSource.Play();
	}

	public void Update()
	{
		if(CDTimer(ref cooldown, ref timeElapsedd)) 
		{
			PlayRandomClip();
			timeElapsedd = 0f;
		}
	}
    private bool CDTimer(ref float cooldown, ref float timeElapsed)
    {
        timeElapsed += Time.deltaTime;
        if (timeElapsed >= cooldown)
        {
            return true;
        }
        else { return false; }
    }

}