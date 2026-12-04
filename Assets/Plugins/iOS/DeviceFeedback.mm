#import <AVFoundation/AVFoundation.h>
#import <UIKit/UIKit.h>

static AVSpeechSynthesizer *storybookSpeaker;

extern "C" void StorybookSpeak(const char *message) {
    if (message == nullptr) return;
    NSString *text = [NSString stringWithUTF8String:message];
    if (text.length == 0) return;
    dispatch_async(dispatch_get_main_queue(), ^{
        AVSpeechUtterance *utterance = [[AVSpeechUtterance alloc] initWithString:text];
        utterance.rate = AVSpeechUtteranceDefaultSpeechRate * 0.88f;
        if (storybookSpeaker == nil) storybookSpeaker = [AVSpeechSynthesizer new];
        [storybookSpeaker speakUtterance:utterance];
    });
}

extern "C" void StorybookStopSpeech(void) {
    dispatch_async(dispatch_get_main_queue(), ^{
        if (storybookSpeaker != nil)
            [storybookSpeaker stopSpeakingAtBoundary:AVSpeechBoundaryImmediate];
    });
}

extern "C" void StorybookVibrate(void) {
    dispatch_async(dispatch_get_main_queue(), ^{
        if (@available(iOS 10.0, *)) {
            UIImpactFeedbackGenerator *feedback = [[UIImpactFeedbackGenerator alloc] initWithStyle:UIImpactFeedbackStyleLight];
            [feedback prepare];
            [feedback impactOccurred];
        }
    });
}
