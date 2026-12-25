# Releasing Simplex Solver

1. Push the tested commit to `main` and check [CI](https://github.com/DeLinev/SimplexSolver/actions/workflows/ci.yml).
2. Choose a new tag in the form `vMAJOR.MINOR.PATCH`. For example, after `v1.0.0`, use `v1.0.1` for fixes, `v1.1.0` for compatible features or `v2.0.0` for breaking changes.
3. From the commit you want to release, create and push just that tag.

   ```sh
   git tag -a v1.0.0 -m "Simplex Solver 1.0.0"
   git push origin v1.0.0
   ```

4. Watch [Draft Windows release](https://github.com/DeLinev/SimplexSolver/actions/workflows/release.yml). It tests the tagged code, sets the app version from the tag and attaches a self-contained x64 ZIP to a draft.
5. Open [Releases](https://github.com/DeLinev/SimplexSolver/releases) and edit the draft. Extract the entire ZIP, run `SimplexMethodApp.exe` and check the [README example](../README.md#try-an-example). Review the generated notes and select **Publish release**.

If a build fails, inspect its logs. Retry temporary failures in Actions. If the code needs a fix, commit it and use a new version tag.
