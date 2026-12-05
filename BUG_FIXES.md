# Identified and fixed issues

## 1. Nested forms in the student list

**Symptom:** the Delete form contained the Lock/Unlock forms. Nested HTML forms are invalid, so browsers can submit unexpected fields or ignore the inner form action.

**Cause:** all administrator controls were added inside the Delete form while expanding the list UI.

**Fix:** Delete, Lock, and Unlock are now independent sibling forms. Each state-changing action keeps its antiforgery token and exact target student ID.

## 2. Profile image upload was not fully visible in the list

**Symptom:** a successfully uploaded profile image appeared on the edit page only, which made it difficult to verify the task result from the student list.

**Cause:** the list view model already held `ProfileImagePath`, but the Razor view did not render it.

**Fix:** the list displays a constrained avatar when a valid image path exists, and a neutral placeholder when it does not. The underlying server validation remains size-, extension-, and signature-based.
