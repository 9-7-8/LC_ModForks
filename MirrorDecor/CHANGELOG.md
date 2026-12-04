# Changelog

## 81.0.0 (MirrorDecor v81 Patch)
- First release. A small plugin on top of quackandcheese's MirrorDecor 1.3.3, which it needs installed; it ships none of MirrorDecor's files.
- MirrorDecor no longer frees the mirror's render texture while the mirror camera still draws into it. Before, Unity logged "Releasing render texture that is set as Camera.targetTexture!" each time the main menu was built (seen with MoreCompany installed, after going back to the menu and on quit).
- When the size doesn't change, nothing is released at all; when it does (the LethalSettings slider), the texture is taken off its cameras, resized, and given back.
- No settings of its own; MirrorDecor's settings are unchanged.
