using System;
using System.Collections.Generic;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.Windows.Forms;
using TUIO;

public class TuioDemo : Form, TuioListener
{
    private TuioClient client;

    // FULL TEMPLATE (nothing removed)
    private Dictionary<long, TuioObject> objectList = new Dictionary<long, TuioObject>();
    private Dictionary<long, TuioCursor> cursorList = new Dictionary<long, TuioCursor>();
    private Dictionary<long, TuioBlob> blobList = new Dictionary<long, TuioBlob>();

    private int width, height;

    // UI STATE
    private int currentScreen = -1; // -1 = Initial, 0 = Admin, 1 = Customer
    private int lastID = -1;

    private class ProductItem
    {
        public string Name;
        public string Company;
        public string Price;
        public string Offer;
        public string Location;
        public string Special1;
        public string Special2;
        public Image ProductImage;

        public ProductItem(string name, string company, string price, string offer,
                        string location, string special1, string special2, Image productImage)
        {
            Name = name;
            Company = company;
            Price = price;
            Offer = offer;
            Location = location;
            Special1 = special1;
            Special2 = special2;
            ProductImage = productImage;
        }
    }

    private List<ProductItem> milkItems;
    private int currentMilkIndex = 0;

    private List<ProductItem> snackItems;
    private int currentSnackIndex = 0;

    private List<ProductItem> fruitItems;
    private int currentFruitIndex = 0;

    private List<ProductItem> coffeeItems;
    private int currentCoffeeIndex = 0;

    Image milk1Img;
    Image milk2Img;
    Image milk3Img;
    Image milk4Img;
    Image milk5Img;

    public TuioDemo()
    {
        width = Screen.PrimaryScreen.Bounds.Width;
        height = Screen.PrimaryScreen.Bounds.Height;

        this.WindowState = FormWindowState.Maximized;
        this.FormBorderStyle = FormBorderStyle.None;
        this.DoubleBuffered = true;

        client = new TuioClient(3333);
        client.addTuioListener(this);
        client.connect();

        // Load Milk images safely
        milk1Img = Image.FromFile("milk1.png");
        milk2Img = Image.FromFile("milk2.png");
        milk3Img = Image.FromFile("milk3.png");
        milk4Img = Image.FromFile("milk4.png");
        milk5Img = Image.FromFile("milk5.png");

        // Initialize Milk items
        milkItems = new List<ProductItem>();
        milkItems.Add(new ProductItem(
            "Fresh Milk", "LactoFarm", "$2.50", "15% Discount",
            "Aisle 4 - Dairy Section", "Buy 2 get 1 free", "Extra loyalty points", milk1Img));

        milkItems.Add(new ProductItem(
            "Full Cream Milk", "DairyPure", "$2.80", "10% Discount",
            "Aisle 4 - Dairy Section", "Family pack available", "Bonus rewards", milk2Img));

        milkItems.Add(new ProductItem(
            "Low Fat Milk", "GreenCow", "$2.40", "12% Discount",
            "Aisle 4 - Dairy Section", "Healthy choice offer", "Member cashback", milk3Img));

        milkItems.Add(new ProductItem(
            "Organic Milk", "Nature Drop", "$3.20", "20% Discount",
            "Aisle 4 - Organic Dairy", "Limited-time sale", "Eco shopper points", milk4Img));

        milkItems.Add(new ProductItem(
            "Chocolate Milk", "Happy Farm", "$2.90", "Buy 1 Get 1 50%",
            "Aisle 5 - Kids Dairy", "Popular with kids", "Weekend offer", milk5Img));

        // Load Snack images safely (assuming snak1.png, etc. exist)
        Image snak1 = null, snak2 = null, snak3 = null, snak4 = null;
        try { snak1 = Image.FromFile("snak1.png"); } catch { }
        try { snak2 = Image.FromFile("snak2.png"); } catch { }
        try { snak3 = Image.FromFile("snak3.png"); } catch { }
        try { snak4 = Image.FromFile("snak4.png"); } catch { }

        // Initialize Snack items
        snackItems = new List<ProductItem>();
        snackItems.Add(new ProductItem(
            "Kit Kat", "Nestle", "$1.99", "No Offer",
            "Aisle 2 - Snacks", "Classic chocolate wafer", "Great for sharing", snak1));

        snackItems.Add(new ProductItem(
            "Goodies Cheesy PuFFS", "Goodies", "$4.99", "Family Pack",
            "Aisle 2 - Snacks", "Crunchy & Cheesy", "Ideal for parties", snak2));

        snackItems.Add(new ProductItem(
            "Takis", "Barcel", "$4.99", "Spicy Deal",
            "Aisle 3 - Spicy Snacks", "Bold chili & lime", "Fiery snack", snak3));

        snackItems.Add(new ProductItem(
            "Tostitos", "Frito-Lay", "$1.99", "Dipping Fun",
            "Aisle 3 - Chips", "Crispy tortilla chips", "Perfect for salsa", snak4));

        // Load Fruit images safely
        Image fruit0 = null, fruit1 = null, fruit2 = null;
        try { fruit0 = Image.FromFile("0.png"); } catch { }
        try { fruit1 = Image.FromFile("1.png"); } catch { }
        try { fruit2 = Image.FromFile("2.png"); } catch { }

        // Initialize Fruit items
        fruitItems = new List<ProductItem>();
        fruitItems.Add(new ProductItem(
            "Fresh Apple", "Local Orchard", "$1.50/kg", "Daily Fresh",
            "Aisle 1 - Fresh Produce", "Crisp and juicy", "Vitamin C rich", fruit0));

        fruitItems.Add(new ProductItem(
            "Ripe Mango", "Tropical Farms", "$2.99/kg", "Seasonal Buy",
            "Aisle 1 - Exotic Fruits", "Sweet & fragrant", "Perfect for smoothies", fruit1));

        fruitItems.Add(new ProductItem(
            "Juicy Orange", "Citrus Grove", "$2.00/kg", "Juicing Bundle",
            "Aisle 1 - Fresh Produce", "Great for fresh juice", "High immunity booster", fruit2));

        Image coffee0 = null, coffee1 = null, coffee2 = null, coffee3 =null;
        try { coffee0 = Image.FromFile("coffee0.png"); } catch { }
        try { coffee1 = Image.FromFile("coffee1.png"); } catch { }
        try { coffee2 = Image.FromFile("coffee2.png"); } catch { }
        try { coffee3 = Image.FromFile("coffee3.png"); } catch { }

        coffeeItems = new List<ProductItem>();
        coffeeItems.Add(new ProductItem(
        "Arabica Coffee Beans", "Colombian Highlands", "$12.99/kg", "Premium Roast",
        "Aisle 3 - Coffee & Beverages", "Smooth and aromatic", "100% Arabica beans", coffee0));

        coffeeItems.Add(new ProductItem(
            "Espresso Ground Coffee", "Italian Roast Co.", "$9.50/kg", "Barista Choice",
            "Aisle 3 - Coffee & Beverages", "Rich and bold flavor", "Perfect for espresso machines", coffee1));

        coffeeItems.Add(new ProductItem(
            "Instant Coffee", "Nescafe Classic", "$6.75/200g", "Quick Brew",
            "Aisle 3 - Coffee & Beverages", "Fast and convenient", "Dissolves instantly in hot water", coffee2));

        coffeeItems.Add(new ProductItem(
            "Cold Brew Coffee", "Starbucks Cold Brew", "$4.99/bottle", "Ready to Drink",
            "Aisle 3 - Coffee & Beverages", "Smooth and refreshing", "Low acidity, served chilled", coffee3));


    }


    // =========================
    // TUIO OBJECTS
    // =========================

    public void addTuioObject(TuioObject tobj)
    {
        lock (objectList)
            objectList[tobj.SessionID] = tobj;
    }

    public void updateTuioObject(TuioObject tobj)
    {
        lock (objectList)
            objectList[tobj.SessionID] = tobj;
    }

    public void removeTuioObject(TuioObject tobj)
    {
        lock (objectList)
            objectList.Remove(tobj.SessionID);
    }

    // =========================
    // TUIO CURSORS (RESTORED)
    // =========================

    public void addTuioCursor(TuioCursor tcur)
    {
        lock (cursorList)
            cursorList[tcur.SessionID] = tcur;
    }

    public void updateTuioCursor(TuioCursor tcur)
    {
        lock (cursorList)
            cursorList[tcur.SessionID] = tcur;
    }

    public void removeTuioCursor(TuioCursor tcur)
    {
        lock (cursorList)
            cursorList.Remove(tcur.SessionID);
    }

    // =========================
    // TUIO BLOBS (RESTORED)
    // =========================

    public void addTuioBlob(TuioBlob tblb)
    {
        lock (blobList)
            blobList[tblb.SessionID] = tblb;
    }

    public void updateTuioBlob(TuioBlob tblb)
    {
        lock (blobList)
            blobList[tblb.SessionID] = tblb;
    }

    public void removeTuioBlob(TuioBlob tblb)
    {
        lock (blobList)
            blobList.Remove(tblb.SessionID);
    }

    // =========================
    // REFRESH
    // =========================

    public void refresh(TuioTime frameTime)
    {
        this.Invalidate();
    }

    // =========================
    // MAIN DRAW
    // =========================

    private void CheckIDState()
    {
        int detectedID = -1;

        lock (objectList)
        {
            foreach (TuioObject tobj in objectList.Values)
            {
                detectedID = tobj.SymbolID; // Take the last detected ID
            }
        }

        // Only change screen if we're in Initial (-1) or resetting
        if (currentScreen == -1 || detectedID == 11)
        {
            if (detectedID == 0)
            {
                currentScreen = 0; // Admin
            }
            else if (detectedID == 1)
            {
                currentScreen = 1; // Customer
            }
            else if (detectedID == 11)
            {
                currentScreen = -1; // Reset to Initial
            }
        }

        lastID = detectedID;
    }

    protected override void OnPaintBackground(PaintEventArgs pe)
    {
        Graphics g = pe.Graphics;

        int detectedID = -1;

        lock (objectList)
        {
            foreach (TuioObject tobj in objectList.Values)
                detectedID = tobj.SymbolID;
        }

        CheckIDState();
        switch (currentScreen)
        {
            case 0:
                DrawAdmin(g);
                break;
            case 1:
                DrawCustomer(g);
                break;
            default:
                DrawInitial(g);
                break;
        }

        // Debug visuals
        DrawObjects(g);
        DrawCursors(g);
        DrawBlobs(g);
    }

    // =========================
    // INITIAL SCREEN
    // =========================

    private void DrawInitial(Graphics g)
    {
        // Gradient background
        using (LinearGradientBrush bgBrush = new LinearGradientBrush(
            new Rectangle(0, 0, width, height),
            Color.FromArgb(255, 200, 230, 255),
            Color.FromArgb(255, 255, 255, 255),
            LinearGradientMode.Vertical))
        {
            g.FillRectangle(bgBrush, 0, 0, width, height);
        }

        // Fonts
        Font titleFont = new Font("Segoe UI", 42, FontStyle.Bold);
        Font subtitleFont = new Font("Segoe UI", 20, FontStyle.Regular);
        Font instructionFont = new Font("Segoe UI", 16, FontStyle.Italic);

        // Center alignment
        StringFormat center = new StringFormat()
        {
            Alignment = StringAlignment.Center
        };

        // Main Title
        g.DrawString("SMART SHOPPING SYSTEM", titleFont, Brushes.DarkBlue, width / 2, height / 6, center);

        // Subtitle
        g.DrawString("Touchless Sign-In Platform", subtitleFont, Brushes.DimGray, width / 2, height / 6 + 70, center);

        // Instructions
        g.DrawString("Step 1: Place your card on the reader", instructionFont, Brushes.Gray, width / 2, height / 3 + 40, center);
        g.DrawString("Step 2: Wait for the system to detect your ID", instructionFont, Brushes.Gray, width / 2, height / 3 + 70, center);
        g.DrawString("Step 3: Admins or Customers will be routed automatically", instructionFont, Brushes.Gray, width / 2, height / 3 + 100, center);

        // Panels for Admin and Customer with subtle shadows and rounded corners
        DrawPanel(g, width / 4 - 150, height / 2 + 80, 300, 180, Color.LightSkyBlue, "ADMIN", true);
        DrawPanel(g, 3 * width / 4 - 150, height / 2 + 80, 300, 180, Color.LightGreen, "CUSTOMER", true);


    }

    // Updated DrawPanel to support rounded corners and shadow
    private void DrawPanel(Graphics g, int x, int y, int w, int h, Color color, string text, bool rounded = false)
    {
        Rectangle panelRect = new Rectangle(x, y, w, h);

        // Shadow
        using (SolidBrush shadow = new SolidBrush(Color.FromArgb(80, 0, 0, 0)))
        {
            g.FillRectangle(shadow, panelRect.X + 5, panelRect.Y + 5, panelRect.Width, panelRect.Height);
        }

        // Panel
        if (rounded)
        {
            using (GraphicsPath path = RoundedRect(panelRect, 20))
            using (SolidBrush brush = new SolidBrush(color))
            {
                g.FillPath(brush, path);
            }
        }
        else
        {
            using (SolidBrush brush = new SolidBrush(color))
            {
                g.FillRectangle(brush, panelRect);
            }
        }

        // Text
        using (Font f = new Font("Segoe UI", 20, FontStyle.Bold))
        using (SolidBrush textBrush = new SolidBrush(Color.White))
        {
            StringFormat sf = new StringFormat { Alignment = StringAlignment.Center, LineAlignment = StringAlignment.Center };
            g.DrawString(text, f, textBrush, panelRect, sf);
        }
    }

    // Helper to create rounded rectangles
    private GraphicsPath RoundedRect(Rectangle bounds, int radius)
    {
        int diameter = radius * 2;
        GraphicsPath path = new GraphicsPath();
        path.AddArc(bounds.X, bounds.Y, diameter, diameter, 180, 90);
        path.AddArc(bounds.Right - diameter, bounds.Y, diameter, diameter, 270, 90);
        path.AddArc(bounds.Right - diameter, bounds.Bottom - diameter, diameter, diameter, 0, 90);
        path.AddArc(bounds.X, bounds.Bottom - diameter, diameter, diameter, 90, 90);
        path.CloseFigure();
        return path;
    }

    // =========================
    // ADMIN SCREEN
    // =========================
    private void DrawAdmin(Graphics g)
    {
        // Gradient background
        using (LinearGradientBrush bgBrush = new LinearGradientBrush(
            new Rectangle(0, 0, width, height),
            Color.FromArgb(255, 220, 240, 255),
            Color.FromArgb(255, 255, 255, 255),
            LinearGradientMode.Vertical))
        {
            g.FillRectangle(bgBrush, 0, 0, width, height);
        }

        // Fonts
        Font titleFont = new Font("Segoe UI", 36, FontStyle.Bold);
        Font statusFont = new Font("Segoe UI", 18, FontStyle.Bold);
        Font instructionFont = new Font("Segoe UI", 16, FontStyle.Italic);

        // Title
        g.DrawString("ADMIN DASHBOARD", titleFont, Brushes.DarkBlue, width / 2, 40, new StringFormat()
        {
            Alignment = StringAlignment.Center
        });

        // Panel dimensions
        int panelWidth = 400;
        int panelHeight = 150;
        int spacing = 50; // Vertical spacing between panels
        int startY = 120; // Top offset
        int centerX = width / 2 - panelWidth / 2; // Center horizontally

        // Panels for system status
        DrawPanel(g, centerX, startY, panelWidth, panelHeight, Color.LightSkyBlue, "System: ONLINE", true);
        DrawPanel(g, centerX, startY + panelHeight + spacing, panelWidth, panelHeight, Color.LightSkyBlue, "Tracking: ACTIVE", true);
        DrawPanel(g, centerX, startY + 2 * (panelHeight + spacing), panelWidth, panelHeight, Color.LightSkyBlue, "Cameras: RUNNING", true);

        // Instructions at the bottom
        g.DrawString("Place the sign-out card to return to Initial Screen", instructionFont, Brushes.Red, width / 2, height - 60, new StringFormat()
        {
            Alignment = StringAlignment.Center
        });
    }

    // =========================
    // CUSTOMER SCREEN
    // =========================

    // Tracking central category and cart
    private int lastCategoryID = -1;              // last category selected (2-6)
    private int cartCount = 0;                    // cart item counter
    private bool showAddToCartMessage = false;    // temporary message flag
    private bool addToCartTriggered = false;
    private int lastCentralID = -1;               // last central marker

    // Milk assistant variables
    private bool milkModeActivated = false;       // true if Milk overlay active
    private int lastMarkerX = 120;                // last marker X position
    private int lastMarkerY = 200;                // last marker Y position

    // Gesture tracking state class (generalized for each marker)
    private class MarkerGestureState
    {
        public bool WasPositive90 = false;
        public bool WasNegative90 = false;
        public bool ReturnedToCenter = true;
    }

    private MarkerGestureState marker2State = new MarkerGestureState(); // Snacks
    private MarkerGestureState marker3State = new MarkerGestureState(); // Milk
    private MarkerGestureState marker4State = new MarkerGestureState(); // Fruit
    private MarkerGestureState marker5State = new MarkerGestureState(); // Coffee

    private void HandleRotationGesture(float angleDeg, MarkerGestureState state, ref int currentIndex, int listCount)
    {
        if (listCount == 0) return;

        // Normalize angle from [0, 360] to [-180, 180] to properly check negative angles (left rotation)
        if (angleDeg > 180) angleDeg -= 360;

        if (angleDeg >= 70 && angleDeg <= 110 && state.ReturnedToCenter)
        {
            state.WasPositive90 = true;
            state.WasNegative90 = false;
            state.ReturnedToCenter = false;
        }

        if (angleDeg <= -70 && angleDeg >= -110 && state.ReturnedToCenter)
        {
            state.WasNegative90 = true;
            state.WasPositive90 = false;
            state.ReturnedToCenter = false;
        }

        // Expanded absolute center threshold to make it easier for user to hit 0 degrees
        if (angleDeg >= -30 && angleDeg <= 30 && !state.ReturnedToCenter)
        {
            if (state.WasPositive90)
            {
                currentIndex++;
                if (currentIndex >= listCount) currentIndex = 0; // Wrap around
            }
            if (state.WasNegative90)
            {
                currentIndex--;
                if (currentIndex < 0) currentIndex = listCount - 1; // Wrap around
            }

            state.WasPositive90 = false;
            state.WasNegative90 = false;
            state.ReturnedToCenter = true;
        }
    }

    private void DrawCategoryAssistantUI(Graphics g, ProductItem item, string categoryName, int panelX, int panelY, int panelWidth, int panelHeight)
    {
        Font titleFont = new Font("Segoe UI", 26, FontStyle.Bold);
        Font infoFont = new Font("Segoe UI", 16, FontStyle.Regular);
        Font smallFont = new Font("Segoe UI", 12, FontStyle.Italic);

        // Panel background
        using (SolidBrush panelBrush = new SolidBrush(Color.FromArgb(200, 173, 216, 230))) // semi-transparent light blue
        {
            g.FillRectangle(panelBrush, panelX, panelY, panelWidth, panelHeight);
        }

        // Panel border
        using (Pen pen = new Pen(Color.DarkBlue, 3))
        {
            g.DrawRectangle(pen, panelX, panelY, panelWidth, panelHeight);
        }

        StringFormat centerFormat = new StringFormat { Alignment = StringAlignment.Center };

        // Header
        g.DrawString("SMART SHOPPING ASSISTANT", titleFont, Brushes.DarkBlue, panelX + panelWidth / 2, panelY + 20, centerFormat);
        g.DrawString(categoryName + " Category", infoFont, Brushes.Black, panelX + panelWidth / 2, panelY + 60, centerFormat);

        // Product image
        int imgW = 160;
        int imgH = 160;
        if (item.ProductImage != null)
        {
            g.DrawImage(item.ProductImage, new Rectangle(panelX + 20, panelY + 100, imgW, imgH));
        }

        // Product info (text right of image)
        float infoX = panelX + 200;
        float infoY = panelY + 100;
        float lineSpacing = 28;

        g.DrawString(item.Name, new Font("Segoe UI", 20, FontStyle.Bold), Brushes.Black, infoX, infoY);
        g.DrawString("Company: " + item.Company, infoFont, Brushes.Gray, infoX, infoY + lineSpacing);
        g.DrawString("Price: " + item.Price, infoFont, Brushes.DarkGreen, infoX, infoY + 2 * lineSpacing);
        g.DrawString("Offer: " + item.Offer, infoFont, Brushes.OrangeRed, infoX, infoY + 3 * lineSpacing);
        g.DrawString("Location: " + item.Location, infoFont, Brushes.Black, infoX, infoY + 4 * lineSpacing);
        g.DrawString("Special: " + item.Special1 + " | " + item.Special2, infoFont, Brushes.Green, infoX, infoY + 5 * lineSpacing);

        // Gesture instructions
        g.DrawString("Rotate marker right to go NEXT", smallFont, Brushes.Gray, panelX + panelWidth / 2, panelY + panelHeight - 45, centerFormat);
        g.DrawString("Rotate marker left to go PREVIOUS", smallFont, Brushes.Gray, panelX + panelWidth / 2, panelY + panelHeight - 25, centerFormat);
    }

    private void DrawCustomer(Graphics g)
    {
        g.Clear(Color.White);

        Font titleFont = new Font("Segoe UI", 34, FontStyle.Bold);
        Font panelFont = new Font("Segoe UI", 20, FontStyle.Bold);
        Font infoFont = new Font("Segoe UI", 16, FontStyle.Regular);
        Font hintFont = new Font("Segoe UI", 12, FontStyle.Italic);
        StringFormat centerFormat = new StringFormat() { Alignment = StringAlignment.Center };

        g.DrawString("WELCOME CUSTOMER", titleFont, Brushes.DarkGreen, width / 2, 40, centerFormat);

        int panelWidth = width / 4 - 40;
        int panelHeight = 200;
        int topY = 120;
        int spacing = 20;
        int startX = 20;

        // Draw main 4 category panels (always visible)
        DrawPanel(g, startX, topY, panelWidth, panelHeight, Color.LightPink, "Snacks\n(TUIO 2)", panelFont);
        DrawPanel(g, startX + panelWidth + spacing, topY, panelWidth, panelHeight, Color.LightYellow, "Milk\n(TUIO 3)", panelFont);
        DrawPanel(g, startX + 2 * (panelWidth + spacing), topY, panelWidth, panelHeight, Color.LightCyan, "Fruit\n(TUIO 4)", panelFont);
        DrawPanel(g, startX + 3 * (panelWidth + spacing), topY, panelWidth, panelHeight, Color.LightSalmon, "Coffee\n(TUIO 5)", panelFont);

        int centralID = lastCategoryID; // default to last selected

        bool foundCartID = false;

        // Check TUIO objects for valid IDs
        if (objectList.Count > 0)
        {
            lock (objectList)
            {
                foreach (var obj in objectList.Values)
                {
                    if (obj.SymbolID == 6)
                    {
                        foundCartID = true;
                        if (!addToCartTriggered)
                        {
                            cartCount++;
                            addToCartTriggered = true;
                        }
                    }

                    if (obj.SymbolID >= 2 && obj.SymbolID <= 6)
                    {
                        centralID = obj.SymbolID;   // update last seen ID
                        lastCategoryID = centralID; // remember for next draw

                        if (centralID == 2) // Snacks marker detected
                        {
                            HandleRotationGesture((float)(obj.Angle / Math.PI * 180.0f), marker2State, ref currentSnackIndex, snackItems.Count);
                        }
                        else if (centralID == 3) // Milk marker detected
                        {
                            HandleRotationGesture((float)(obj.Angle / Math.PI * 180.0f), marker3State, ref currentMilkIndex, milkItems.Count);
                        }
                        else if (centralID == 4) // Fruit marker detected
                        {
                            HandleRotationGesture((float)(obj.Angle / Math.PI * 180.0f), marker4State, ref currentFruitIndex, fruitItems.Count);
                        }
                        else if (centralID == 5) // Fruit marker detected
                        {
                            HandleRotationGesture((float)(obj.Angle / Math.PI * 180.0f), marker5State, ref currentCoffeeIndex, coffeeItems.Count);
                        }
                    }
                }
            }
        }

        if (!foundCartID)
        {
            addToCartTriggered = false;
        }

        // Middle panel: always visible, updates if valid ID is present
        int middlePanelWidth = width / 2;
        int middlePanelHeight = 450;
        int middlePanelX = width / 2 - middlePanelWidth / 2;
        int middlePanelY = topY + panelHeight + 50;

        if (centralID != -1)
        {
            // Show dynamic category assistant if ID 2, 3, or 4
            if (centralID == 2)
            {
                if (snackItems.Count > 0)
                    DrawCategoryAssistantUI(g, snackItems[currentSnackIndex], "Snacks", middlePanelX, middlePanelY, middlePanelWidth, middlePanelHeight);
            }
            else if (centralID == 3)
            {
                if (milkItems.Count > 0)
                    DrawCategoryAssistantUI(g, milkItems[currentMilkIndex], "Milk", middlePanelX, middlePanelY, middlePanelWidth, middlePanelHeight);
            }
            else if (centralID == 4)
            {
                if (fruitItems.Count > 0)
                    DrawCategoryAssistantUI(g, fruitItems[currentFruitIndex], "Fruit", middlePanelX, middlePanelY, middlePanelWidth, middlePanelHeight);
            }
            else if (centralID == 5) 
            {
                if (coffeeItems.Count > 0)
                    DrawCategoryAssistantUI(g, coffeeItems[currentCoffeeIndex], "Coffee", middlePanelX, middlePanelY, middlePanelWidth, middlePanelHeight);
            }

            else
            {
                string cardText = "";
                Color cardColor = Color.LightBlue;

                switch (centralID)
                {
                    case 5: cardText = "Category 4\nSpecial Items\nAvailable: 30 units"; cardColor = Color.LightSalmon; break;
                    case 6: cardText = "Item added to cart!"; cardColor = Color.LightGreen; break;
                }

                DrawPanel(g, middlePanelX, middlePanelY, middlePanelWidth, middlePanelHeight, cardColor, cardText, panelFont);
            }
        }
        else
        {
            // No valid category ID yet, keep middle panel empty
            DrawPanel(g, middlePanelX, middlePanelY, middlePanelWidth, middlePanelHeight, Color.White, "", panelFont);
        }

        // Cart panel
        int cartWidth = 200;
        int cartHeight = 120;
        int cartX = 20;
        int cartY = height / 2 - cartHeight / 2;
        DrawPanel(g, cartX, cartY, cartWidth, cartHeight, Color.LightGoldenrodYellow, $"Cart\nItems: {cartCount}", panelFont);

        // Instructions
        g.DrawString(
            "Place category card on the table to view details. Use Add-to-Cart card to collect items.",
            infoFont, Brushes.Black, width / 2, height - 80, centerFormat
        );
        g.DrawString(
            "Add-to-Cart card: TUIO ID 6",
            hintFont, Brushes.DarkGray, width / 2, height - 50, centerFormat
        );
    }

    // =========================
    // PANEL COMPONENT
    // =========================

    private void DrawPanel(Graphics g, int x, int y, int width, int height, Color color, string text, Font font)
    {
        // Draw rounded rectangle or regular rectangle
        using (SolidBrush brush = new SolidBrush(color))
        {
            g.FillRectangle(brush, x, y, width, height);
        }

        // Draw border
        using (Pen pen = new Pen(Color.Gray, 2))
        {
            g.DrawRectangle(pen, x, y, width, height);
        }

        // Draw text centered
        StringFormat sf = new StringFormat
        {
            Alignment = StringAlignment.Center,
            LineAlignment = StringAlignment.Center
        };
        g.DrawString(text, font, Brushes.Black, new RectangleF(x, y, width, height), sf);
    }

    // =========================
    // DEBUG VISUALS
    // =========================

    private void DrawObjects(Graphics g)
    {
        lock (objectList)
        {
            foreach (TuioObject tobj in objectList.Values)
            {
                float x = tobj.getX() * width;
                float y = tobj.getY() * height;

                g.FillEllipse(Brushes.Red, x - 20, y - 20, 40, 40);
                g.DrawString("ID:" + tobj.SymbolID, new Font("Arial", 10), Brushes.Black, x - 20, y - 40);
            }
        }
    }

    private void DrawCursors(Graphics g)
    {
        lock (cursorList)
        {
            foreach (TuioCursor cur in cursorList.Values)
            {
                float x = cur.getX() * width;
                float y = cur.getY() * height;

                g.FillEllipse(Brushes.Blue, x - 10, y - 10, 20, 20);
            }
        }
    }

    private void DrawBlobs(Graphics g)
    {
        lock (blobList)
        {
            foreach (TuioBlob blob in blobList.Values)
            {
                float x = blob.getX() * width;
                float y = blob.getY() * height;

                g.DrawEllipse(Pens.Purple, x - 30, y - 30, 60, 60);
            }
        }
    }

    // =========================
    // MAIN
    // =========================

    [STAThread]
    public static void Main()
    {
        Application.EnableVisualStyles();
        Application.Run(new TuioDemo());
    }
}