import { useState, useEffect } from 'react';
import { useParams, useNavigate } from 'react-router-dom';
import { Calendar, MapPin, Users, IndianRupee, Clock, ArrowLeft, Loader2, AlertCircle } from 'lucide-react';
import { format } from 'date-fns';
import { Button } from '@/components/ui/button';
import { Badge } from '@/components/ui/badge';
import { Progress } from '@/components/ui/progress';
import Navbar from '@/components/layout/Navbar';
import Footer from '@/components/layout/Footer';
import BookingForm from '@/components/match/BookingForm';
import PlayersList from '@/components/match/PlayersList';
import { Match, CreateBookingDTO } from '@/types';
import { useToast } from '@/hooks/use-toast';
import { toast } from 'sonner';
import { cn } from '@/lib/utils';
import { getMatchDetails, createBooking, confirmBooking } from '@/services/api';
import { initiateRazorpayPayment } from '@/utils/razorpay';

const MatchDetails = () => {
  const { matchId } = useParams<{ matchId: string }>();
  const navigate = useNavigate();
  const { toast: toastHook } = useToast();
  
  const [match, setMatch] = useState<Match | null>(null);
  const [isLoading, setIsLoading] = useState(true);
  const [isBooking, setIsBooking] = useState(false);

  useEffect(() => {
    const fetchMatch = async () => {
      if (!matchId) return;
      setIsLoading(true);
      try {
        const data = await getMatchDetails(parseInt(matchId));
        setMatch(data);
      } catch (error) {
        console.error('Failed to fetch match:', error);
        setMatch(null);
      } finally {
        setIsLoading(false);
      }
    };
    fetchMatch();
  }, [matchId]);

  const handleBooking = async (data: CreateBookingDTO) => {
    setIsBooking(true);
    
    try {
      // Create booking and get Razorpay order details
      const bookingResponse = await createBooking(data);
      
      // Initiate Razorpay payment
      await initiateRazorpayPayment(bookingResponse, {
        onSuccess: async (response) => {
          try {
            // Confirm booking with payment details
            await confirmBooking(bookingResponse.bookingId, {
              razorpayOrderId: response.razorpay_order_id,
              razorpayPaymentId: response.razorpay_payment_id,
              razorpaySignature: response.razorpay_signature,
            });
            
            toast.success('Booking confirmed!');
            navigate(`/booking-success/${bookingResponse.bookingId}`);
          } catch (error) {
            console.error('Payment confirmation failed:', error);
            toastHook({
              title: 'Confirmation Failed',
              description: 'Payment received but confirmation failed. Please contact support.',
              variant: 'destructive',
            });
          }
        },
        onFailure: (error) => {
          toastHook({
            title: 'Payment Failed',
            description: error,
            variant: 'destructive',
          });
        },
        onDismiss: () => {
          toastHook({
            title: 'Payment Cancelled',
            description: 'You cancelled the payment. Your booking is not confirmed.',
            variant: 'destructive',
          });
        },
      });
    } catch (error) {
      console.error('Booking failed:', error);
      toastHook({
        title: 'Booking Failed',
        description: 'Something went wrong. Please try again.',
        variant: 'destructive',
      });
    } finally {
      setIsBooking(false);
    }
  };

  if (isLoading) {
    return (
      <div className="min-h-screen bg-background">
        <Navbar />
        <div className="flex items-center justify-center min-h-[80vh]">
          <Loader2 className="w-10 h-10 text-primary animate-spin" />
        </div>
      </div>
    );
  }

  if (!match) {
    return (
      <div className="min-h-screen bg-background">
        <Navbar />
        <div className="flex flex-col items-center justify-center min-h-[80vh] text-center px-4">
          <AlertCircle className="w-16 h-16 text-muted-foreground/30 mb-4" />
          <h1 className="text-2xl font-bold text-foreground mb-2">Match Not Found</h1>
          <p className="text-muted-foreground mb-6">The match you're looking for doesn't exist or has been removed.</p>
          <Button onClick={() => navigate('/')} className="gap-2">
            <ArrowLeft className="w-4 h-4" />
            Back to Home
          </Button>
        </div>
      </div>
    );
  }

  const isFull = match.availableSlots === 0;
  const slotsPercentage = ((match.totalSlots - match.availableSlots) / match.totalSlots) * 100;
  
  // Dynamic color based on slot availability
  const getProgressColor = () => {
    if (isFull) return 'bg-destructive';
    if (slotsPercentage >= 80) return 'bg-orange-500';
    if (slotsPercentage >= 60) return 'bg-amber-500';
    if (slotsPercentage >= 40) return 'bg-emerald-500';
    return 'bg-success';
  };
  
  const getTextColor = () => {
    if (isFull) return 'text-destructive';
    if (slotsPercentage >= 80) return 'text-orange-600';
    if (slotsPercentage >= 60) return 'text-amber-600';
    if (slotsPercentage >= 40) return 'text-emerald-600';
    return 'text-success';
  };

  return (
    <div className="min-h-screen bg-background">
      <Navbar />

      <main className="pt-24 pb-16">
        <div className="container mx-auto px-4">
          {/* Back Button */}
          <Button
            variant="ghost"
            onClick={() => navigate('/')}
            className="mb-6 gap-2 text-muted-foreground hover:text-foreground"
          >
            <ArrowLeft className="w-4 h-4" />
            Back to Matches
          </Button>

          <div className="grid grid-cols-1 lg:grid-cols-3 gap-8">
            {/* Left Column - Match Info */}
            <div className="lg:col-span-2 space-y-6">
              {/* Match Header Card */}
              <div className="glass-card p-6 lg:p-8 space-y-6 animate-fade-in">
                <div className="flex items-start justify-between flex-wrap gap-4">
                  <div className="space-y-2">
                    <div className="flex items-center gap-2 text-primary text-lg font-semibold">
                      <Calendar className="w-5 h-5" />
                      <span>{format(new Date(match.matchDate), 'EEEE, MMMM d, yyyy')}</span>
                    </div>
                    <div className="flex items-center gap-2 text-muted-foreground">
                      <Clock className="w-5 h-5" />
                      <span>{format(new Date(match.matchDate), 'h:mm a')}</span>
                    </div>
                  </div>
                  
                  {isFull ? (
                    <Badge variant="destructive" className="text-sm">FULLY BOOKED</Badge>
                  ) : (
                    <Badge variant="success" className="text-sm">OPEN FOR BOOKING</Badge>
                  )}
                </div>

                <div className="flex items-start gap-3">
                  <MapPin className="w-5 h-5 text-primary shrink-0 mt-0.5" />
                  <span className="text-foreground">{match.location}</span>
                </div>

                {match.description && (
                  <p className="text-muted-foreground">{match.description}</p>
                )}

                {/* Slots & Price */}
                <div className="grid grid-cols-1 sm:grid-cols-2 gap-4 pt-4 border-t border-border">
                  <div className="space-y-3">
                    <div className="flex items-center justify-between text-sm">
                      <div className="flex items-center gap-2">
                        <Users className="w-4 h-4 text-muted-foreground" />
                        <span className="text-muted-foreground">Slots</span>
                      </div>
                      <span className={cn("font-semibold", getTextColor())}>
                        {match.availableSlots} / {match.totalSlots} available
                      </span>
                    </div>
                    <Progress value={slotsPercentage} className="h-2" indicatorClassName={getProgressColor()} />
                  </div>

                  <div className="flex items-center justify-between sm:justify-end gap-4">
                    <span className="text-muted-foreground text-sm">Price per player</span>
                    <div className="flex items-center gap-1">
                      <IndianRupee className="w-5 h-5 text-primary" />
                      <span className="text-2xl font-bold text-foreground">{match.pricePerSlot}</span>
                    </div>
                  </div>
                </div>
              </div>

              {/* Booked Players */}
              <div className="glass-card p-6 animate-fade-in" style={{ animationDelay: '100ms' }}>
                <div className="flex items-center justify-between mb-4">
                  <h2 className="text-lg font-semibold text-foreground">Booked Players</h2>
                  <Badge variant="secondary">
                    {match.bookedPlayerNames.length} players
                  </Badge>
                </div>
                <PlayersList players={match.bookedPlayerNames} />
              </div>
            </div>

            {/* Right Column - Booking Form */}
            <div className="lg:col-span-1">
              <div className="glass-card p-6 sticky top-24 animate-fade-in" style={{ animationDelay: '200ms' }}>
                <h2 className="text-xl font-semibold text-foreground mb-6">Book Your Slot</h2>
                
                {isFull ? (
                  <div className="text-center py-8">
                    <AlertCircle className="w-12 h-12 mx-auto mb-4 text-muted-foreground/30" />
                    <h3 className="font-semibold text-foreground mb-2">Match is Full</h3>
                    <p className="text-sm text-muted-foreground mb-4">
                      All slots have been booked for this match.
                    </p>
                    <Button variant="outline" onClick={() => navigate('/')}>
                      View Other Matches
                    </Button>
                  </div>
                ) : (
                  <BookingForm
                    match={match}
                    onSubmit={handleBooking}
                    isLoading={isBooking}
                  />
                )}
              </div>
            </div>
          </div>
        </div>
      </main>

      <Footer />
    </div>
  );
};

export default MatchDetails;
