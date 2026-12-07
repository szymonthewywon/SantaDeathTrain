using System.Collections.Generic;
using UnityEngine;

public class AudioManager : MonoBehaviour
{
	[SerializeField] AudioClip[] AudioClipList;
	[SerializeField] AudioSource SfxSource;
	[SerializeField] AudioSource TalkSource;
	Dictionary<string, Clip> AudioClips = new Dictionary<string, Clip>();
	Clip selectedClip;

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
		SfxSource.resource = GetClip(key);
		SfxSource.Play();
	}

	public void Talk()
	{
		TalkSource.Play();
	}

	public void Update()
	{
		
	}


}