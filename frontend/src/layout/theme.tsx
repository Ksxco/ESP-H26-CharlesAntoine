import { createTheme } from "@mui/material/styles";

const theme = createTheme({
    palette: {
    mode: "dark",
    primary: {
      main: "#2196f3", // bleu vif pour boutons, onglets, accents
      contrastText: "#fff",
    },
    secondary: {
      main: "#64b5f6", // bleu clair pour hover, highlights
      contrastText: "#fff",
    },
    background: {
      default: "#0d1b2a", // fond global très foncé bleu
      paper: "#1b2a44",   // fond des cards, AppBar, modals
    },
    text: {
      primary: "#e3f2fd",  // texte principal clair
      secondary: "#90caf9", // texte secondaire
    },
    action: {
      hover: "#1565c0", // bleu foncé pour hover sur boutons, cartes
      selected: "#1976d2",
    },
  },
  typography: {
    fontFamily: "'Roboto', sans-serif",
    h1: { color: "#e3f2fd" },
    h2: { color: "#e3f2fd" },
    h3: { color: "#e3f2fd" },
    h4: { color: "#e3f2fd" },
    h5: { color: "#e3f2fd" },
    h6: { color: "#e3f2fd" },
    body1: { color: "#e3f2fd" },
    body2: { color: "#90caf9" },
  },
  components: {
    MuiButton: {
      styleOverrides: {
        root: {
          borderRadius: 8,
          textTransform: "none",
        },
        containedPrimary: {
          backgroundColor: "#2196f3",
          color: "#fff",
          "&:hover": {
            backgroundColor: "#1565c0",
          },
        },
        outlinedPrimary: {
          borderColor: "#2196f3",
          color: "#fff",
          "&:hover": {
            backgroundColor: "#1565c0",
          },
        },
      },
    },
    MuiAppBar: {
      styleOverrides: {
        root: {
          backgroundColor: "#1b2a44",
        },
      },
    },
    MuiTabs: {
      styleOverrides: {
        indicator: {
          backgroundColor: "#2196f3",
        },
      },
    },
    MuiTab: {
      styleOverrides: {
        root: {
          textTransform: "none",
          "&.Mui-selected": {
            color: "#fff",
            backgroundColor: "#2196f3",
            borderRadius: 8,
          },
        },
      },
    },
    MuiPaper: {
      styleOverrides: {
        root: {
          backgroundColor: "#1b2a44",
        },
      },
    },
    MuiTextField: {
      styleOverrides: {
        root: {
          "& input": {
            color: "#e3f2fd",
          },
          "& label": {
            color: "#90caf9",
          },
          "& .MuiOutlinedInput-root": {
            "& fieldset": {
              borderColor: "#1565c0",
            },
            "&:hover fieldset": {
              borderColor: "#2196f3",
            },
            "&.Mui-focused fieldset": {
              borderColor: "#64b5f6",
            },
          },
        },
      },
    },
  },
});

export default theme;