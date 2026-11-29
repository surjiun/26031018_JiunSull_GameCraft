// -------------------------------------------------------------------------------------------------------------------------------------------------------------
// Author: 3dapi (https://github.com/3dapi)
// -------------------------------------------------------------------------------------------------------------------------------------------------------------

#define ACTIVE_GLC2DLIB

internal static class AppMain
{
#if ACTIVE_GLC2DLIB

	[STAThread]
	private static void Main()
	{
		ApplicationConfiguration.Initialize();

		try
		{
			// 생성자에서 파일을 읽다가 실패하는 경우도 이 범위에서 받는다.
			using GameMain app = new();
			app.Run();
		}
		catch (FileNotFoundException error)
		{
			ShowFileError("필요한 리소스 파일이 없습니다.", error);
		}
		catch (DirectoryNotFoundException error)
		{
			ShowFileError("리소스 폴더를 찾을 수 없습니다.", error);
		}
		catch (InvalidDataException error)
		{
			ShowFileError("리소스 파일의 형식을 읽을 수 없습니다.", error);
		}
		catch (UnauthorizedAccessException error)
		{
			ShowFileError("리소스 파일을 읽을 권한이 없습니다.", error);
		}
		catch (IOException error)
		{
			ShowFileError("리소스 파일을 읽는 중 문제가 발생했습니다.", error);
		}
	}

	private static void ShowFileError(string reason, Exception error)
	{
		// 사용자에게는 원인과 경로를, 디버그 출력에는 원래 예외 정보를 남긴다.
		string message = reason + Environment.NewLine + Environment.NewLine + error.Message;
		if (error is FileNotFoundException missingFile)
		{
			if (string.IsNullOrWhiteSpace(missingFile.FileName) == false)
			{
				message += Environment.NewLine + "파일: " + missingFile.FileName;
			}
		}
		System.Diagnostics.Debug.WriteLine(error);
		MessageBox.Show(message, "리소스 로딩 오류", MessageBoxButtons.OK, MessageBoxIcon.Error);
		Environment.ExitCode = 1;
	}
#endif
}
