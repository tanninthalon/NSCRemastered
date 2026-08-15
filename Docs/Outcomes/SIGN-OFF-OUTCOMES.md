# Sign-Off Gate Outcomes And Manner Values

## Sign-Off Gate Outcomes

- Cause empty: signature hotspot remains hidden.
- Cause filled but probable time empty: signature hotspot remains hidden.
- Cause and probable time filled but manner `Null`: signature hotspot remains hidden.
- Cause and probable time filled but manner `Unknown`: signature hotspot remains hidden.
- Cause and probable time filled with `Accident`, `Natural`, `Suicide`, or `Homicide`: signature hotspot becomes available.
- Signing once: report enters signed state, signature appears, hotspot disappears, interaction locks, and evaluation loads.
- Signing again: `TrySignCase` returns false because the case is already signed.
- Sign-off validation checks completeness, not forensic correctness.

## Manner Values

- `Null`: internal empty state; invalid for sign-off.
- `Unknown`: authored uncertainty state; currently invalid for sign-off.
- `Accident`: valid completeness value, even when incorrect for this case.
- `Natural`: valid completeness value, even when incorrect for this case.
- `Suicide`: valid completeness value, even when incorrect for this case.
- `Homicide`: valid completeness value and correct for the current case.
